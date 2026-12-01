'use strict';
Ui.navbar('cardapio');

const CHAVE_CARRINHO = 'edoce_carrinho';
let categorias = [];
let produtos = [];
let filtro = 0;                       // 0 = todas as categorias
let carrinho = lerCarrinho();         // [{ produtoId, nome, preco, quantidade }]

// ---------- carrinho (só no navegador até o pedido ser finalizado) ----------
function lerCarrinho() {
  try { return JSON.parse(localStorage.getItem(CHAVE_CARRINHO)) || []; } catch { return []; }
}
function salvarCarrinho() { localStorage.setItem(CHAVE_CARRINHO, JSON.stringify(carrinho)); }

// Mantém o carrinho coerente com o cardápio atual (preço, estoque, itens removidos)
function sincronizarCarrinho() {
  carrinho = carrinho
    .map(item => {
      const p = produtos.find(x => x.id === item.produtoId);
      if (!p || !p.disponivel || p.estoque <= 0) return null;
      return { produtoId: p.id, nome: p.nome, preco: p.preco, quantidade: Math.min(item.quantidade, p.estoque) };
    })
    .filter(Boolean);
  salvarCarrinho();
}

function adicionar(produtoId) {
  const produto = produtos.find(p => p.id === produtoId);
  if (!produto) return;
  const item = carrinho.find(i => i.produtoId === produtoId);
  const atual = item ? item.quantidade : 0;

  if (atual + 1 > produto.estoque) {
    Ui.alerta('alertas', `Só temos ${produto.estoque} unidade(s) de "${produto.nome}" em estoque.`, 'warning');
    return;
  }
  if (item) item.quantidade++;
  else carrinho.push({ produtoId: produto.id, nome: produto.nome, preco: produto.preco, quantidade: 1 });

  salvarCarrinho();
  renderCarrinho();
}

function alterarQuantidade(produtoId, delta) {
  const item = carrinho.find(i => i.produtoId === produtoId);
  const produto = produtos.find(p => p.id === produtoId);
  if (!item || !produto) return;

  const nova = item.quantidade + delta;
  if (nova <= 0) { carrinho = carrinho.filter(i => i.produtoId !== produtoId); }
  else if (nova > produto.estoque) { Ui.alerta('alertaCarrinho', `Estoque máximo de "${produto.nome}": ${produto.estoque}.`, 'warning'); return; }
  else { item.quantidade = nova; }

  salvarCarrinho();
  renderCarrinho();
}

// ---------- telas ----------
function classeCategoria(nome) {
  const n = nome.toLowerCase();
  if (n.includes('doce')) return 'cat-doce';
  if (n.includes('salgad')) return 'cat-salgada';
  if (n.includes('bebida')) return 'cat-bebida';
  return '';
}

function renderFiltros() {
  const botoes = [{ id: 0, nome: 'Todas' }, ...categorias];
  document.getElementById('filtros').innerHTML = botoes.map(c =>
    `<button type="button" class="chip ${c.id === filtro ? 'ativo' : ''}" data-acao="filtro" data-id="${c.id}" aria-pressed="${c.id === filtro}">${esc(c.nome)}</button>`
  ).join('');
}

function renderVitrine() {
  const alvo = document.getElementById('vitrine');
  const grupos = categorias
    .filter(c => filtro === 0 || c.id === filtro)
    .map(c => ({ categoria: c, itens: produtos.filter(p => p.categoriaId === c.id) }))
    .filter(g => g.itens.length > 0);

  if (grupos.length === 0) {
    alvo.innerHTML = '<p class="text-center text-muted py-5">Nenhum produto disponível no momento.</p>';
    return;
  }

  alvo.innerHTML = grupos.map(g => `
    <section class="secao-categoria" aria-labelledby="cat-${g.categoria.id}">
      <h2 id="cat-${g.categoria.id}">${esc(g.categoria.nome)}</h2>
      <div class="row g-3">
        ${g.itens.map(p => `
          <div class="col-12 col-sm-6 col-lg-4">
            <article class="produto-card ${classeCategoria(g.categoria.nome)} ${p.estoque <= 0 ? 'esgotado' : ''}">
              <div class="corpo">
                <h3>${esc(p.nome)}</h3>
                <p>${esc(p.descricao)}</p>
              </div>
              <div class="rodape">
                <span class="preco">${moeda(p.preco)}</span>
                ${p.estoque > 0
                  ? `<button type="button" class="btn btn-brand btn-sm" data-acao="adicionar" data-id="${p.id}">Adicionar ao Carrinho</button>`
                  : `<span class="badge text-bg-secondary">Esgotado</span>`}
              </div>
            </article>
          </div>`).join('')}
      </div>
    </section>`).join('');
}

function renderCarrinho() {
  const itens = document.getElementById('itensCarrinho');
  const total = carrinho.reduce((soma, i) => soma + i.preco * i.quantidade, 0);
  const quantidade = carrinho.reduce((soma, i) => soma + i.quantidade, 0);

  document.getElementById('contadorCarrinho').textContent = quantidade;
  document.getElementById('totalCarrinho').textContent = moeda(total);
  document.getElementById('btnFinalizar').disabled = carrinho.length === 0;
  document.getElementById('btnLimpar').hidden = carrinho.length === 0;

  if (carrinho.length === 0) {
    itens.innerHTML = '<p class="text-muted">Seu carrinho está vazio. Escolha algo no cardápio.</p>';
    return;
  }

  itens.innerHTML = carrinho.map(i => `
    <div class="item-carrinho">
      <div class="d-flex justify-content-between gap-2">
        <strong>${esc(i.nome)}</strong>
        <span>${moeda(i.preco * i.quantidade)}</span>
      </div>
      <div class="d-flex justify-content-between align-items-center mt-2">
        <div class="btn-group btn-group-sm qtd-ctl" role="group" aria-label="Quantidade de ${esc(i.nome)}">
          <button type="button" class="btn btn-outline-secondary" data-acao="menos" data-id="${i.produtoId}" aria-label="Diminuir">-</button>
          <span class="btn btn-outline-secondary disabled">${i.quantidade}</span>
          <button type="button" class="btn btn-outline-secondary" data-acao="mais" data-id="${i.produtoId}" aria-label="Aumentar">+</button>
        </div>
        <button type="button" class="btn btn-link btn-sm text-danger" data-acao="remover" data-id="${i.produtoId}">Remover</button>
      </div>
    </div>`).join('');
}

// ---------- ações ----------
async function carregar() {
  try {
    [categorias, produtos] = await Promise.all([Api.get('/api/categorias'), Api.get('/api/produtos')]);
    sincronizarCarrinho();
    renderFiltros();
    renderVitrine();
    renderCarrinho();
  } catch (erro) {
    document.getElementById('vitrine').innerHTML = '';
    Ui.alerta('alertas', Api.mensagemErro(erro), 'danger');
  }
}

async function finalizar() {
  const usuario = Api.usuario();
  if (!usuario) { location.href = 'login.html?retorno=index.html'; return; }
  if (usuario.perfil !== 'Cliente') {
    Ui.alerta('alertaCarrinho', 'Somente contas de cliente podem fazer pedidos. Entre com uma conta de cliente.', 'warning');
    return;
  }
  if (carrinho.length === 0) return;

  const botao = document.getElementById('btnFinalizar');
  botao.disabled = true;
  try {
    // Enviamos só o Id e a quantidade: o servidor calcula preços e total
    const pedido = await Api.post('/api/pedidos', {
      itens: carrinho.map(i => ({ produtoId: i.produtoId, quantidade: i.quantidade }))
    });
    carrinho = [];
    salvarCarrinho();
    bootstrap.Offcanvas.getOrCreateInstance(document.getElementById('painelCarrinho')).hide();
    Ui.alerta('alertas', `Pedido #${pedido.id} realizado! Total calculado pelo servidor: ${moeda(pedido.valorTotal)}.`, 'success');
    await carregar();
  } catch (erro) {
    Ui.alerta('alertaCarrinho', Api.mensagemErro(erro), 'danger');
    if (erro.status === 401) setTimeout(() => { location.href = 'login.html?retorno=index.html'; }, 1500);
    renderCarrinho();
  }
}

async function abrirMeusPedidos() {
  const lista = document.getElementById('listaPedidos');
  lista.innerHTML = '<p class="text-muted">Carregando...</p>';
  bootstrap.Modal.getOrCreateInstance(document.getElementById('modalPedidos')).show();
  try {
    const pedidos = await Api.get('/api/pedidos/meus');
    if (pedidos.length === 0) { lista.innerHTML = '<p class="text-muted">Você ainda não fez nenhum pedido.</p>'; return; }
    lista.innerHTML = pedidos.map(p => `
      <article class="painel mb-3">
        <div class="d-flex justify-content-between flex-wrap gap-2">
          <strong>Pedido #${p.id}</strong>
          <span class="badge text-bg-secondary">${esc(p.status)}</span>
        </div>
        <div class="small text-muted mb-2">${esc(dataHora(p.data))}</div>
        <ul class="list-unstyled mb-2">
          ${p.itens.map(i => `<li>${i.quantidade}x ${esc(i.produtoNome)} <span class="text-muted">(${moeda(i.precoUnitario)} cada)</span> - ${moeda(i.subtotal)}</li>`).join('')}
        </ul>
        <div class="text-end preco">${moeda(p.valorTotal)}</div>
      </article>`).join('');
  } catch (erro) {
    lista.innerHTML = `<div class="alert alert-danger">${esc(Api.mensagemErro(erro))}</div>`;
  }
}

// ---------- eventos ----------
document.addEventListener('click', e => {
  const alvo = e.target.closest('[data-acao]');
  if (!alvo) return;
  const id = Number(alvo.dataset.id);
  switch (alvo.dataset.acao) {
    case 'filtro': filtro = id; renderFiltros(); renderVitrine(); break;
    case 'adicionar': adicionar(id); break;
    case 'mais': alterarQuantidade(id, 1); break;
    case 'menos': alterarQuantidade(id, -1); break;
    case 'remover': carrinho = carrinho.filter(i => i.produtoId !== id); salvarCarrinho(); renderCarrinho(); break;
  }
});
document.getElementById('btnFinalizar').addEventListener('click', finalizar);
document.getElementById('btnLimpar').addEventListener('click', () => { carrinho = []; salvarCarrinho(); renderCarrinho(); });
document.getElementById('btnMeusPedidos').addEventListener('click', abrirMeusPedidos);

const usuarioAtual = Api.usuario();
document.getElementById('btnMeusPedidos').hidden = !(usuarioAtual && usuarioAtual.perfil === 'Cliente');

carregar();
