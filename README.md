# Lanchonete EdeDoce - API de Pedidos (Desafio 03)

API REST em **ASP.NET Core (.NET 10)** com Entity Framework Core + MySQL, autenticação **JWT**, perfis **Admin/Cliente**, documentação **Swagger** e interface web em **Bootstrap**.

Tema: *Sistema de Pedidos de Lanchonete*. O cliente escolhe itens na vitrine, adiciona ao carrinho e, ao finalizar, só o `produtoId` e a `quantidade` vão para a API. O servidor calcula o total e salva o histórico.

## Como executar

1. **Requisitos:** .NET SDK 10, MySQL (Workbench) e Visual Studio 2022+ (ou VS Code).
2. **Banco:** edite `desafio_sprint3/appsettings.json` e troque `SEU_USUARIO` e `SUA_SENHA` pelos dados do seu MySQL. O banco `LanchoneteDB` é criado pela migration.
3. **Chave JWT:** troque `Jwt:Key` por uma frase sua com 32 ou mais caracteres. Em projeto real, use `dotnet user-secrets` e não envie a chave ao GitHub.
4. **Migration** (Console do Gerenciador de Pacotes, projeto `desafio_sprint3`):
   ```
   Add-Migration InicialLanchonete
   Update-Database
   ```
   Pela CLI: `dotnet ef migrations add InicialLanchonete` e `dotnet ef database update`.
5. **Rodar:** `F5` no Visual Studio ou `dotnet run --project desafio_sprint3`.
   Na primeira execução o *seeder* cria categorias, produtos e dois usuários.

| Endereço | O que é |
|---|---|
| `http://localhost:5257/` | Interface web (vitrine) |
| `http://localhost:5257/login.html` | Login e cadastro |
| `http://localhost:5257/admin.html` | Painel do administrador |
| `http://localhost:5257/swagger` | Documentação e testes da API |

> As portas vêm de `Properties/launchSettings.json`. Ajuste se as suas forem diferentes.

## Usuários de teste

| Perfil | E-mail | Senha |
|---|---|---|
| Admin | `admin@edoce.com` | `Admin@123` |
| Cliente 1 | `cliente@edoce.com` | `Cliente@123` |
| Cliente 2 | `moose@edoce.com` | `Moose@123` |

## Endpoints

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/auth/registro` | Público (cria Cliente) |
| POST | `/api/auth/login` | Público |
| GET | `/api/categorias`, `/api/categorias/{id}` | Público |
| POST / PUT / DELETE | `/api/categorias` | Admin |
| GET | `/api/produtos?categoriaId=` , `/api/produtos/{id}` | Público (só disponíveis; Admin vê todos) |
| POST / PUT / DELETE | `/api/produtos` | Admin |
| POST | `/api/pedidos` | Cliente |
| GET | `/api/pedidos/meus` | Cliente |
| GET | `/api/pedidos/{id}` | Dono do pedido ou Admin |
| GET | `/api/pedidos` | Admin |
| PUT | `/api/pedidos/{id}/status` | Admin |

### Exemplo de pedido

```json
POST /api/pedidos
{ "itens": [ { "produtoId": 2, "quantidade": 2 }, { "produtoId": 7, "quantidade": 1 } ] }
```

Não existe preço, total, data nem usuário no corpo: tudo é definido pelo servidor (o usuário vem do token).

### Formato padrão de erro

```json
{ "status": 400, "mensagem": "Dados inválidos.", "erros": [ "O preço deve ser maior que zero." ] }
```

| Código | Quando |
|---|---|
| 200 / 201 / 204 | Sucesso / criado / excluído |
| 400 | Dado inválido ou regra de negócio (ex.: estoque insuficiente) |
| 401 | Sem token ou token inválido |
| 403 | Perfil sem permissão |
| 404 | Recurso não encontrado |
| 409 | Conflito (e-mail repetido, categoria com produtos, produto já vendido) |
| 500 | Erro interno (sem detalhes expostos) |

## Testar

- **Swagger:** faça login em `POST /api/auth/login`, copie o `token`, clique em **Authorize** e cole o token.
- **Postman:** importe `docs/Lanchonete_EdeDoce.postman_collection.json` e rode a coleção na ordem (Collection Runner). Ela guarda os tokens sozinha e valida status e regras (total calculado, estoque devolvido ao cancelar etc.).

## Estrutura

```
desafio_sprint3/
  Controllers/   recebem a requisição e devolvem o status HTTP
  Services/      regras de negócio (PedidoService, TokenService...)
  Repositories/  acesso ao banco via EF Core
  Models/        entidades
  DTOs/          entrada e saída da API
  Data/          AppDbContext e seeder
  Middleware/    tratamento global de erros
  wwwroot/       interface web (HTML, JS, Bootstrap)
  docs/          arquitetura e coleção do Postman
```

Detalhes no documento [`docs/ARQUITETURA.md`](docs/ARQUITETURA.md).
