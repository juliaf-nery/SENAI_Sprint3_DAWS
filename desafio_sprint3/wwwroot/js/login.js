'use strict';
Ui.navbar('login');

// Só aceita voltar para estas páginas (evita redirecionar para endereços externos)
const PAGINAS_PERMITIDAS = ['index.html', 'admin.html'];

function destinoApos(perfil) {
  const retorno = new URLSearchParams(location.search).get('retorno');
  if (retorno && PAGINAS_PERMITIDAS.includes(retorno)) {
    if (retorno !== 'admin.html' || perfil === 'Admin') return retorno;
  }
  return perfil === 'Admin' ? 'admin.html' : 'index.html';
}

function concluir(token) {
  Api.salvarToken(token.token);
  location.href = destinoApos(token.perfil);
}

document.getElementById('formLogin').addEventListener('submit', async e => {
  e.preventDefault();
  const botao = e.submitter;
  botao.disabled = true;
  try {
    const token = await Api.post('/api/auth/login', {
      email: document.getElementById('loginEmail').value,
      senha: document.getElementById('loginSenha').value
    });
    concluir(token);
  } catch (erro) {
    Ui.alerta('alertaLogin', Api.mensagemErro(erro), 'danger');
    botao.disabled = false;
  }
});

document.getElementById('formRegistro').addEventListener('submit', async e => {
  e.preventDefault();
  const botao = e.submitter;
  botao.disabled = true;
  try {
    const token = await Api.post('/api/auth/registro', {
      nome: document.getElementById('regNome').value,
      email: document.getElementById('regEmail').value,
      senha: document.getElementById('regSenha').value
    });
    concluir(token);
  } catch (erro) {
    Ui.alerta('alertaRegistro', Api.mensagemErro(erro), 'danger');
    botao.disabled = false;
  }
});
