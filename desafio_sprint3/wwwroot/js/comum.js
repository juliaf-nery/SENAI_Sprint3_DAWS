// Funções compartilhadas por todas as páginas: acesso à API, alertas e barra de navegação.
'use strict';

function esc(texto) {
  return String(texto ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
}

const moeda = valor => new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(valor);
const dataHora = texto => new Date(texto).toLocaleString('pt-BR');

const Api = (() => {
  const CHAVE_TOKEN = 'edoce_token';

  const obterToken = () => localStorage.getItem(CHAVE_TOKEN);
  const salvarToken = token => localStorage.setItem(CHAVE_TOKEN, token);
  const sair = () => localStorage.removeItem(CHAVE_TOKEN);

  // Lê os dados do usuário dentro do próprio token (só para exibir na tela; a API é quem valida)
  function usuario() {
    const token = obterToken();
    if (!token) return null;
    try {
      const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
      const bytes = Uint8Array.from(atob(base64), c => c.charCodeAt(0));
      const dados = JSON.parse(new TextDecoder().decode(bytes));
      if (dados.exp * 1000 < Date.now()) { sair(); return null; }
      return { id: dados.sub, nome: dados.name, email: dados.email, perfil: dados.role };
    } catch {
      sair();
      return null;
    }
  }

  async function requisitar(metodo, url, corpo) {
    const cabecalhos = { 'Content-Type': 'application/json' };
    const token = obterToken();
    if (token) cabecalhos['Authorization'] = 'Bearer ' + token;

    const resposta = await fetch(url, {
      method: metodo,
      headers: cabecalhos,
      body: corpo !== undefined ? JSON.stringify(corpo) : undefined
    });

    const texto = await resposta.text();
    let dados = null;
    if (texto) { try { dados = JSON.parse(texto); } catch { /* resposta sem JSON */ } }

    if (!resposta.ok) {
      const erro = new Error(dados?.mensagem || `Erro ${resposta.status}`);
      erro.status = resposta.status;
      erro.erros = dados?.erros || [];
      if (resposta.status === 401 && token) sair();   // token vencido ou inválido
      throw erro;
    }
    return dados;
  }

  function mensagemErro(erro) {
    if (erro instanceof TypeError) return 'Não foi possível conectar à API. Verifique se ela está em execução.';
    return [erro.message, ...(erro.erros || [])].filter(Boolean).join('\n');
  }

  return {
    obterToken, salvarToken, sair, usuario, mensagemErro,
    get: url => requisitar('GET', url),
    post: (url, corpo) => requisitar('POST', url, corpo),
    put: (url, corpo) => requisitar('PUT', url, corpo),
    delete: url => requisitar('DELETE', url)
  };
})();

const Ui = {
  // Mostra um alerta do Bootstrap dentro do elemento com o id informado
  alerta(idContainer, mensagem, tipo = 'info') {
    const container = document.getElementById(idContainer);
    if (!container) return;
    const div = document.createElement('div');
    div.className = `alert alert-${tipo} alert-dismissible fade show`;
    div.setAttribute('role', 'alert');
    div.innerHTML = esc(mensagem).replace(/\n/g, '<br>') +
      '<button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Fechar"></button>';
    container.replaceChildren(div);
  },

  navbar(paginaAtual) {
    const u = Api.usuario();
    const el = document.getElementById('navbar');
    if (!el) return;
    el.innerHTML = `
      <nav class="navbar navbar-expand-sm navbar-dark app-nav">
        <div class="container">
          <a class="navbar-brand" href="index.html">EdeDoce</a>
          <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#menuNav"
                  aria-controls="menuNav" aria-expanded="false" aria-label="Abrir menu">
            <span class="navbar-toggler-icon"></span>
          </button>
          <div class="collapse navbar-collapse" id="menuNav">
            <ul class="navbar-nav me-auto">
              <li class="nav-item"><a class="nav-link ${paginaAtual === 'cardapio' ? 'active' : ''}" href="index.html">Cardápio</a></li>
              ${u && u.perfil === 'Admin'
                ? `<li class="nav-item"><a class="nav-link ${paginaAtual === 'admin' ? 'active' : ''}" href="admin.html">Administração</a></li>` : ''}
            </ul>
            <div class="d-flex align-items-center gap-2 text-white">
              ${u
                ? `<span class="small">Olá, ${esc(u.nome)}</span><button class="btn btn-sm btn-outline-light" id="btnSair" type="button">Sair</button>`
                : `<a class="btn btn-sm btn-outline-light" href="login.html">Entrar</a>`}
            </div>
          </div>
        </div>
      </nav>`;
    document.getElementById('btnSair')?.addEventListener('click', () => { Api.sair(); location.href = 'index.html'; });
  }
};
