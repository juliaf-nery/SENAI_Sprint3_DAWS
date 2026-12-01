'use strict';
Ui.navbar('admin');

const STATUS = ['Aberto', 'Pago', 'Entregue', 'Cancelado'];
let categorias = [];
let produtos = [];

// ---------- proteção da página (a API também valida: isto é só para a tela) ----------
const usuario = Api.usuario();
if (!usuario) {
  location.href = 'login.html?retorno=admin.html';
} else if (usuario.perfil !== 'Admin') {
  document.getElementById('acessoNegado').hidden = false;
} else {
  document.getElementById('conteudoAdmin').hidden = false;
  iniciar();
}

async function iniciar() {
  await Promise.all([carregarCategorias(), carregarProdutos()]);
  document.getElementById('tabPedidos').addEventListener('shown.bs.tab', carregarPedidos);
}

function tratarErro(erro, idAlerta = 'alertas') {
  Ui.alerta(idAlerta, Api.mensagemErro(erro), 'danger');
  if (erro.status === 401) setTimeout(() => { location.href = 'login.html?retorno=admin.html'; }, 1500);
}

// ================= PRODUTOS =================
async function carregarCategorias() {
  try {
    categorias = await Api.get('/api/categorias');
    document.getElementById('prodCategoria').innerHTML =
      '<option value="" disabled selected>Selecione...</option>' +
      categorias.map(c => `<option value="${c.id}">${esc(c.nome)}</option>`).join('');
    renderCategorias();
  } catch (erro) { tratarErro(erro); }
}

async function carregarProdutos() {
  try {
    produtos = await Api.get('/api/produtos');   // como Admin, a API devolve também os indisponíveis
    const corpo = document.getElementById('tabelaProdutos');
    if (produtos.length === 0) { corpo.innerHTML = '<tr><td colspan="6" class="text-muted">Nenhum produto cadastrado.</td></tr>'; return; }
    corpo.innerHTML = produtos.map(p => `
      <tr>
        <td>${esc(p.nome)}</td>
        <td>${esc(p.categoriaNome)}</td>
        <td class="text-end">${moeda(p.preco)}</td>
        <td class="text-end">${p.estoque}</td>
        <td>${p.disponivel ? '<span class="badge text-bg-success">Disponível</span>' : '<span class="badge text-bg-secondary">Indisponível</span>'}</td>
        <td class="text-end text-nowrap">
          <button type="button" class="btn btn-sm btn-outline-secondary" data-acao="editar" data-id="${p.id}">Editar</button>
          <button type="button" class="btn btn-sm btn-outline-danger" data-acao="excluir" data-id="${p.id}">Excluir</button>
        </td>
      </tr>`).join('');
  } catch (erro) { tratarErro(erro); }
}

function limparFormulario() {
  document.getElementById('formProduto').reset();
  document.getElementById('prodId').value = '';
  document.getElementById('prodCategoria').selectedIndex = 0;
  document.getElementById('prodDisponivel').checked = true;
  document.getElementById('tituloForm').textContent = 'Novo produto';
  document.getElementById('btnSalvarProduto').textContent = 'Cadastrar produto';
  document.getElementById('btnCancelarEdicao').hidden = true;
}

function editarProduto(id) {
  const p = produtos.find(x => x.id === id);
  if (!p) return;
  document.getElementById('prodId').value = p.id;
  document.getElementById('prodNome').value = p.nome;
  document.getElementById('prodDescricao').value = p.descricao;
  document.getElementById('prodPreco').value = p.preco;
  document.getElementById('prodEstoque').value = p.estoque;
  document.getElementById('prodCategoria').value = p.categoriaId;
  document.getElementById('prodDisponivel').checked = p.disponivel;
  document.getElementById('tituloForm').textContent = `Editando: ${p.nome}`;
  document.getElementById('btnSalvarProduto').textContent = 'Salvar alterações';
  document.getElementById('btnCancelarEdicao').hidden = false;
  document.getElementById('formProduto').scrollIntoView({ behavior: 'smooth', block: 'start' });
}

async function excluirProduto(id) {
  const p = produtos.find(x => x.id === id);
  if (!p || !confirm(`Excluir o produto "${p.nome}"?`)) return;
  try {
    await Api.delete(`/api/produtos/${id}`);
    Ui.alerta('alertas', `Produto "${p.nome}" excluído.`, 'success');
    await carregarProdutos();
  } catch (erro) { tratarErro(erro); }
}

document.getElementById('formProduto').addEventListener('submit', async e => {
  e.preventDefault();
  const id = document.getElementById('prodId').value;
  const corpo = {
    nome: document.getElementById('prodNome').value,
    descricao: document.getElementById('prodDescricao').value,
    preco: Number(document.getElementById('prodPreco').value),
    estoque: Number(document.getElementById('prodEstoque').value),
    disponivel: document.getElementById('prodDisponivel').checked,
    categoriaId: Number(document.getElementById('prodCategoria').value)
  };
  try {
    if (id) await Api.put(`/api/produtos/${id}`, corpo);
    else await Api.post('/api/produtos', corpo);
    Ui.alerta('alertas', id ? 'Produto atualizado.' : 'Produto cadastrado.', 'success');
    limparFormulario();
    await carregarProdutos();
  } catch (erro) { tratarErro(erro); }
});
document.getElementById('btnCancelarEdicao').addEventListener('click', limparFormulario);

// ================= CATEGORIAS =================
function renderCategorias() {
  document.getElementById('tabelaCategorias').innerHTML = categorias.map(c => `
    <tr>
      <td>${esc(c.nome)}</td>
      <td class="text-end"><button type="button" class="btn btn-sm btn-outline-danger" data-acao="excluirCategoria" data-id="${c.id}">Excluir</button></td>
    </tr>`).join('') || '<tr><td colspan="2" class="text-muted">Nenhuma categoria.</td></tr>';
}

document.getElementById('formCategoria').addEventListener('submit', async e => {
  e.preventDefault();
  try {
    await Api.post('/api/categorias', { nome: document.getElementById('catNome').value });
    document.getElementById('catNome').value = '';
    Ui.alerta('alertas', 'Categoria cadastrada.', 'success');
    await carregarCategorias();
  } catch (erro) { tratarErro(erro); }
});

async function excluirCategoria(id) {
  const c = categorias.find(x => x.id === id);
  if (!c || !confirm(`Excluir a categoria "${c.nome}"?`)) return;
  try {
    await Api.delete(`/api/categorias/${id}`);
    Ui.alerta('alertas', `Categoria "${c.nome}" excluída.`, 'success');
    await carregarCategorias();
  } catch (erro) { tratarErro(erro); }
}

// ================= PEDIDOS =================
async function carregarPedidos() {
  const corpo = document.getElementById('tabelaPedidos');
  try {
    const pedidos = await Api.get('/api/pedidos');
    if (pedidos.length === 0) { corpo.innerHTML = '<tr><td colspan="6" class="text-muted">Nenhum pedido realizado ainda.</td></tr>'; return; }
    corpo.innerHTML = pedidos.map(p => `
      <tr>
        <td>${p.id}</td>
        <td>${esc(dataHora(p.data))}</td>
        <td>${esc(p.usuarioNome)}</td>
        <td class="text-end">${moeda(p.valorTotal)}</td>
        <td><span class="badge text-bg-secondary">${esc(p.status)}</span></td>
        <td class="text-end text-nowrap">
          <button type="button" class="btn btn-sm btn-link" data-acao="detalhes" data-id="${p.id}">Itens</button>
          <label class="visually-hidden" for="status-${p.id}">Novo status do pedido ${p.id}</label>
          <select class="form-select form-select-sm d-inline-block w-auto" id="status-${p.id}">
            ${STATUS.map(s => `<option ${s === p.status ? 'selected' : ''}>${s}</option>`).join('')}
          </select>
          <button type="button" class="btn btn-sm btn-brand" data-acao="salvarStatus" data-id="${p.id}">Salvar</button>
        </td>
      </tr>
      <tr class="d-none" id="detalhes-${p.id}">
        <td></td>
        <td colspan="5">
          <ul class="mb-0">
            ${p.itens.map(i => `<li>${i.quantidade}x ${esc(i.produtoNome)} - ${moeda(i.precoUnitario)} cada (${moeda(i.subtotal)})</li>`).join('')}
          </ul>
        </td>
      </tr>`).join('');
  } catch (erro) { tratarErro(erro); }
}

async function salvarStatus(id) {
  const status = document.getElementById(`status-${id}`).value;
  try {
    await Api.put(`/api/pedidos/${id}/status`, { status });
    Ui.alerta('alertas', `Pedido #${id} atualizado para ${status}.`, 'success');
    await Promise.all([carregarPedidos(), carregarProdutos()]);   // cancelar devolve ao estoque
  } catch (erro) { tratarErro(erro); await carregarPedidos(); }
}

// ================= eventos =================
document.addEventListener('click', e => {
  const alvo = e.target.closest('[data-acao]');
  if (!alvo) return;
  const id = Number(alvo.dataset.id);
  switch (alvo.dataset.acao) {
    case 'editar': editarProduto(id); break;
    case 'excluir': excluirProduto(id); break;
    case 'excluirCategoria': excluirCategoria(id); break;
    case 'detalhes': document.getElementById(`detalhes-${id}`).classList.toggle('d-none'); break;
    case 'salvarStatus': salvarStatus(id); break;
  }
});
