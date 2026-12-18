"use strict";

const lista = document.getElementById("noticias");
const mensagem = document.getElementById("mensagem");
const status = document.getElementById("status");
const botoes = document.querySelectorAll(".category");

let noticias = [];
let categoriaAtiva = "Todas";

function criarItem(noticia) {
  const item = document.createElement("li");
  item.className = "news-item";

  const titulo = document.createElement("h2");
  titulo.className = "news-title";
  const link = document.createElement("a");
  link.href = noticia.link;
  link.target = "_blank";
  link.rel = "noopener noreferrer";
  link.textContent = noticia.titulo;
  titulo.appendChild(link);

  const resumo = document.createElement("p");
  resumo.className = "news-summary";
  resumo.textContent = noticia.resumo;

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

  item.append(titulo, resumo, meta);
  return item;
}

function renderizar() {
  const visiveis = categoriaAtiva === "Todas"
    ? noticias
    : noticias.filter((noticia) => noticia.categoria === categoriaAtiva);

  lista.replaceChildren(...visiveis.map(criarItem));
  mensagem.textContent = visiveis.length === 0 ? "Nenhuma notícia nesta categoria." : "";

  botoes.forEach((botao) => {
    botao.setAttribute("aria-pressed", String(botao.dataset.categoria === categoriaAtiva));
  });

  const rotulo = visiveis.length === 1 ? "notícia" : "notícias";
  status.textContent = `${visiveis.length} ${rotulo} · Categoria: ${categoriaAtiva}`;
}

fetch("data/noticias.json")
  .then((resposta) => {
    if (!resposta.ok) {
      throw new Error(`HTTP ${resposta.status}`);
    }
    return resposta.json();
  })
  .then((dados) => {
    noticias = dados.slice().sort((a, b) => b.data.localeCompare(a.data));
    botoes.forEach((botao) => {
      botao.addEventListener("click", () => {
        categoriaAtiva = botao.dataset.categoria;
        renderizar();
      });
    });
    renderizar();
  })
  .catch(() => {
    mensagem.classList.add("error");
    mensagem.textContent = "Não foi possível carregar as notícias. Sirva o site com um servidor estático (ex.: python -m http.server).";
  });
