"use strict";

const arvore = document.getElementById("arvore");
const abasBarra = document.getElementById("abas");
const painel = document.getElementById("painel");
const painelLista = document.getElementById("painel-lista");
const painelNoticia = document.getElementById("painel-noticia");
const lista = document.getElementById("noticias");
const mensagem = document.getElementById("mensagem");
const status = document.getElementById("status");

let noticias = [];
let selecao = "Todas";
const pastasAbertas = new Set();
// Índices em `noticias` das notícias abertas, na ordem em que foram abertas.
let abas = [];
// -1 é a aba de lista; os demais valores são índices em `noticias`.
let abaAtiva = -1;

let botaoTodas;
const pastas = new Map();
const arquivos = [];

function criarIcone(classe, texto = "") {
  const icone = document.createElement("span");
  icone.className = classe;
  icone.setAttribute("aria-hidden", "true");
  icone.textContent = texto;
  return icone;
}

function criarRotulo(classe, texto) {
  const rotulo = document.createElement("span");
  rotulo.className = classe;
  rotulo.textContent = texto;
  return rotulo;
}

function criarBotao(classe) {
  const botao = document.createElement("button");
  botao.type = "button";
  botao.className = classe;
  return botao;
}

function criarItem(noticia) {
  const item = document.createElement("li");
  item.className = "news-item";

  const titulo = document.createElement("h2");
  titulo.className = "news-title";
  const abrir = criarBotao("news-open");
  abrir.textContent = noticia.titulo;
  abrir.addEventListener("click", () => abrirNoticia(noticias.indexOf(noticia)));
  titulo.appendChild(abrir);

  const resumo = document.createElement("p");
  resumo.className = "news-summary";
  resumo.textContent = noticia.resumo;

  item.append(titulo, resumo, criarMeta(noticia));
  return item;
}

function criarMeta(noticia) {
  const meta = document.createElement("div");
  meta.className = "news-meta";
  const categoria = document.createElement("span");
  categoria.className = "news-category";
  categoria.textContent = noticia.categoria;
  const data = document.createElement("time");
  data.className = "news-date";
  data.setAttribute("datetime", noticia.data);
  data.textContent = noticia.data;
  meta.append(categoria, data);
  return meta;
}

function montarArvore(categorias) {
  botaoTodas = criarBotao("tree-item");
  botaoTodas.append(criarIcone("tree-arrow"), criarIcone("icon-all", "≡"), criarRotulo("tree-label", "Todas"));
  botaoTodas.addEventListener("click", () => selecionar("Todas"));
  const itemTodas = document.createElement("li");
  itemTodas.appendChild(botaoTodas);

  const itens = categorias.map((categoria) => {
    const botao = criarBotao("tree-item tree-folder");
    botao.setAttribute("aria-expanded", "false");
    botao.append(criarIcone("tree-arrow", "›"), criarIcone("icon-folder"), criarRotulo("tree-label", categoria));
    botao.addEventListener("click", () => {
      if (pastasAbertas.has(categoria)) {
        pastasAbertas.delete(categoria);
      } else {
        pastasAbertas.add(categoria);
      }
      selecionar(categoria);
    });

    const conteudo = document.createElement("ul");
    conteudo.className = "tree-files";
    noticias.forEach((noticia, indice) => {
      if (noticia.categoria !== categoria) {
        return;
      }
      const arquivo = criarBotao("tree-item tree-file");
      arquivo.setAttribute("title", noticia.titulo);
      arquivo.append(criarIcone("icon-file"), criarRotulo("tree-label", noticia.titulo));
      arquivo.addEventListener("click", () => abrirNoticia(indice));
      arquivos[indice] = arquivo;
      const itemArquivo = document.createElement("li");
      itemArquivo.appendChild(arquivo);
      conteudo.appendChild(itemArquivo);
    });

    pastas.set(categoria, { botao, conteudo });
    const item = document.createElement("li");
    item.append(botao, conteudo);
    return item;
  });

  arvore.replaceChildren(itemTodas, ...itens);
}

function criarAba(id, rotulo, ativa, aoAtivar, aoFechar) {
  const aba = document.createElement("div");
  aba.className = ativa ? "tab tab-active" : "tab";
  aba.setAttribute("role", "presentation");

  const botao = criarBotao("tab-button");
  botao.id = id;
  botao.setAttribute("role", "tab");
  botao.setAttribute("aria-selected", String(ativa));
  botao.setAttribute("aria-controls", "painel");
  botao.addEventListener("click", aoAtivar);
  aba.appendChild(botao);

  if (aoFechar) {
    botao.setAttribute("title", rotulo);
    botao.append(criarIcone("icon-file"), criarRotulo("tab-label", rotulo));
    const fechar = criarBotao("tab-close");
    fechar.setAttribute("aria-label", `Fechar ${rotulo}`);
    fechar.appendChild(criarIcone("", "×"));
    fechar.addEventListener("click", aoFechar);
    aba.appendChild(fechar);
  } else {
    botao.appendChild(criarRotulo("tab-label", rotulo));
  }
  return aba;
}

function renderizarLista() {
  const visiveis = selecao === "Todas"
    ? noticias
    : noticias.filter((noticia) => noticia.categoria === selecao);

  lista.replaceChildren(...visiveis.map(criarItem));
  mensagem.textContent = visiveis.length === 0 ? "Nenhuma notícia nesta categoria." : "";

  const rotulo = visiveis.length === 1 ? "notícia" : "notícias";
  status.textContent = `${visiveis.length} ${rotulo} · Categoria: ${selecao}`;
}

function renderizarNoticia(noticia) {
  const titulo = document.createElement("h1");
  titulo.className = "article-title";
  titulo.textContent = noticia.titulo;

  const resumo = document.createElement("p");
  resumo.className = "article-summary";
  resumo.textContent = noticia.resumo;

  const link = document.createElement("a");
  link.className = "article-link";
  link.href = noticia.link;
  link.target = "_blank";
  link.rel = "noopener noreferrer";
  link.textContent = "Ler na fonte original";

  painelNoticia.replaceChildren(titulo, criarMeta(noticia), resumo, link);
  status.textContent = `${noticia.categoria} · ${noticia.data} · ${noticia.titulo}`;
}

function renderizar() {
  const focado = document.activeElement;

  if (abaAtiva !== -1) {
    pastasAbertas.add(noticias[abaAtiva].categoria);
  }

  // Árvore: pastas abertas e um único item destacado, o da aba ativa.
  let atual;
  if (abaAtiva !== -1) {
    atual = arquivos[abaAtiva];
  } else if (selecao === "Todas") {
    atual = botaoTodas;
  } else {
    atual = pastas.get(selecao).botao;
  }
  [botaoTodas, ...arquivos].forEach((item) => item.removeAttribute("aria-current"));
  pastas.forEach(({ botao, conteudo }, categoria) => {
    const aberta = pastasAbertas.has(categoria);
    botao.setAttribute("aria-expanded", String(aberta));
    botao.removeAttribute("aria-current");
    conteudo.hidden = !aberta;
  });
  atual.setAttribute("aria-current", "true");

  // Abas: a de lista é fixa e sempre a primeira.
  const elementos = [criarAba("aba-lista", selecao, abaAtiva === -1, () => ativarAba(-1))];
  abas.forEach((indice) => {
    elementos.push(criarAba(`aba-${indice}`, noticias[indice].titulo, abaAtiva === indice,
      () => ativarAba(indice), () => fecharAba(indice)));
  });
  abasBarra.replaceChildren(...elementos);
  const idAtivo = abaAtiva === -1 ? "aba-lista" : `aba-${abaAtiva}`;
  const botaoAtivo = document.getElementById(idAtivo);
  botaoAtivo.closest(".tab").scrollIntoView({ block: "nearest", inline: "nearest" });
  painel.setAttribute("aria-labelledby", idAtivo);

  painelLista.hidden = abaAtiva !== -1;
  painelNoticia.hidden = abaAtiva === -1;
  if (abaAtiva === -1) {
    renderizarLista();
  } else {
    renderizarNoticia(noticias[abaAtiva]);
  }

  // Se o elemento focado saiu da página ou ficou oculto (aba fechada, título da lista), o foco vai para a aba ativa.
  if (focado && focado !== document.body && (!focado.isConnected || focado.closest("[hidden]"))) {
    botaoAtivo.focus();
  }
}

function selecionar(categoria) {
  selecao = categoria;
  abaAtiva = -1;
  renderizar();
}

function ativarAba(indice) {
  abaAtiva = indice;
  renderizar();
}

function abrirNoticia(indice) {
  if (!abas.includes(indice)) {
    abas.push(indice);
  }
  ativarAba(indice);
}

function fecharAba(indice) {
  const posicao = abas.indexOf(indice);
  abas.splice(posicao, 1);
  if (abaAtiva === indice) {
    if (posicao < abas.length) {
      abaAtiva = abas[posicao];
    } else if (posicao > 0) {
      abaAtiva = abas[posicao - 1];
    } else {
      abaAtiva = -1;
    }
  }
  renderizar();
}

fetch("data/noticias.json")
  .then((resposta) => {
    if (!resposta.ok) {
      throw new Error(`HTTP ${resposta.status}`);
    }
    return resposta.json();
  })
  .then((dados) => {
    const categorias = [...new Set(dados.map((noticia) => noticia.categoria))];
    noticias = dados.slice().sort((a, b) => b.data.localeCompare(a.data));
    montarArvore(categorias);
    renderizar();
  })
  .catch(() => {
    mensagem.classList.add("error");
    mensagem.textContent = "Não foi possível carregar as notícias. Sirva o site com um servidor estático (ex.: python -m http.server).";
  });
