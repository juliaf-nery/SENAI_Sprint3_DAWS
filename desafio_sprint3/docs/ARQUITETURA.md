# Arquitetura - Lanchonete EdeDoce

## 1. Visão geral

A aplicação é uma API REST em ASP.NET Core que também serve a interface web (pasta `wwwroot`). O fluxo de uma requisição passa por camadas com responsabilidades separadas:

```mermaid
flowchart LR
    A[Navegador<br/>HTML + JS + Bootstrap] -->|fetch + JWT| B[Controller]
    B --> C[Service]
    C --> D[Repository]
    D --> E[(MySQL)]
    E --> D --> C --> B -->|DTO em JSON| A
```

| Camada | Pasta | Responsabilidade |
|---|---|---|
| Controller | `Controllers/` | Recebe a requisição, aplica `[Authorize]`, chama o Service e devolve o status HTTP. Não tem regra de negócio. |
| Service | `Services/` | Regras de negócio: valida, calcula o total do pedido, controla estoque, gera o JWT. |
| Repository | `Repositories/` | Somente acesso a dados com EF Core (consultas, inclusão, exclusão). |
| Model | `Models/` | Entidades que viram tabelas. |
| DTO | `DTOs/` | Formato de entrada e saída da API. Nunca expomos as entidades nem o hash da senha. |
| Middleware | `Middleware/` | Captura exceções e padroniza o JSON de erro. |

As dependências são injetadas por interface (`AddScoped` no `Program.cs`), o que mantém cada camada independente e testável.

## 2. Modelo de dados

```mermaid
erDiagram
    CATEGORIAS ||--o{ PRODUTOS : agrupa
    USUARIOS ||--o{ PEDIDOS : realiza
    PEDIDOS ||--|{ ITENS_PEDIDO : contem
    PRODUTOS ||--o{ ITENS_PEDIDO : vendido_em
    CATEGORIAS { int Id PK
        varchar Nome }
    PRODUTOS { int Id PK
        varchar Nome
        varchar Descricao
        decimal Preco
        int Estoque
        bool Disponivel
        int CategoriaId FK }
    USUARIOS { int Id PK
        varchar Nome
        varchar Email UK
        varchar SenhaHash
        varchar Perfil }
    PEDIDOS { int Id PK
        datetime Data
        varchar Status
        decimal ValorTotal
        int UsuarioId FK }
    ITENS_PEDIDO { int Id PK
        int Quantidade
        decimal PrecoUnitario
        int PedidoId FK
        int ProdutoId FK }
```

- Não existe tabela de carrinho: o carrinho vive no navegador até o cliente finalizar o pedido.
- Restrições: preço maior que zero, estoque maior ou igual a zero, quantidade maior que zero, e-mail único.
- Todas as chaves estrangeiras usam `DeleteBehavior.Restrict`: não se apaga categoria com produtos nem produto já vendido.

## 3. Decisões de projeto

**DTOs na entrada do pedido.** O cliente envia apenas `produtoId` e `quantidade`. Preço, total, data, status e dono do pedido são decididos no servidor, o que impede adulteração de valores.

**Preço copiado para o item.** `ItemPedido.PrecoUnitario` guarda o preço no momento da compra. Se o produto mudar de preço depois, o histórico continua correto.

**Criação do pedido em uma transação.** O `PedidoService` valida todos os itens, dá baixa no estoque e monta o pedido; um único `SaveChanges` grava pedido, itens e estoque juntos. Se algo falhar, nada é gravado. Cancelar um pedido devolve os itens ao estoque do mesmo modo.

**Autenticação JWT.** `POST /api/auth/login` valida a senha (hash BCrypt) e devolve um token de 2 horas com Id, nome, e-mail e perfil. O Id do usuário de cada pedido vem do token, nunca do corpo da requisição.

**Autorização por perfil.** `[Authorize(Roles = "Admin")]` protege escrita de cardápio e gestão de pedidos; `[Authorize(Roles = "Cliente")]` protege a criação e o histórico de pedidos. O cliente só enxerga os próprios pedidos.

**Erros padronizados.** Exceções de negócio (`BusinessException` 400, `NaoAutorizadoException` 401, `NotFoundException` 404, `ConflictException` 409) são convertidas pelo middleware em `{ status, mensagem, erros }`. Erros inesperados viram 500 sem detalhes internos. Validações de DataAnnotations e respostas 401/403 do JWT usam o mesmo formato.

**Interface web.** HTML + JavaScript (`fetch`) + Bootstrap 5, servida pela própria API (sem necessidade de CORS). A vitrine mantém o carrinho em `localStorage` e mostra o total apenas como estimativa; o total oficial vem do servidor. O painel Admin faz GET, POST, PUT e DELETE de produtos, cadastra categorias e altera o status dos pedidos.

## 4. Limitações conhecidas

- Dois clientes comprando o último item ao mesmo tempo podem causar conflito de estoque. Uma evolução seria controle de concorrência (coluna de versão).
- O registro público sempre cria perfil Cliente; novos Admins são criados pelo seeder ou direto no banco.
- O carrinho não é compartilhado entre dispositivos (vive no navegador).

## 5. Como validar

1. Aplicar as migrations e abrir o Swagger (`/swagger`).
2. Importar a coleção `docs/Lanchonete_EdeDoce.postman_collection.json` e executá-la no Collection Runner.
3. Abrir `/`, entrar como cliente, montar um carrinho e finalizar; depois entrar como Admin e alterar o status do pedido.
