// ============================================
// MUSIC HUB — BIBLIOTECA (JS PURO)
// - 1ª fileira de PLAYLISTS: vem do banco (renderizada pelo Razor)
// - Todo o resto: estático, vem do dados.js
// ============================================

// ===== MP3 POR TÍTULO (usado quando o item não traz data-arquivo) =====
const musicas = {
  'Chico Buarque':           { arquivo: 'audio/chico-buarque.mp3' },
  'Pra sofrer de amor':      { arquivo: 'audio/pra-sofrer-de-amor.mp3' },
  'Antigas':                 { arquivo: 'audio/antigas.mp3' },
  'Tim Maia':                { arquivo: 'audio/tim-maia.mp3' },
  'Meu Trem das 11':         { arquivo: 'audio/meu-trem-das-11.mp3' },
  'Marisa Monte':            { arquivo: 'audio/marisa-monte.mp3' },
  'Jazz pra alma':           { arquivo: 'audio/jazz-pra-alma.mp3' },
  'Academia':                { arquivo: 'audio/academia.mp3' },
  'Trabalha e trabalha':     { arquivo: 'audio/trabalha-e-trabalha.mp3' },
  'Leituras':                { arquivo: 'audio/leituras.mp3' },
  'Pegar trem lotado':       { arquivo: 'audio/pegar-trem-lotado.mp3' },
  'Jogar mine com os crias': { arquivo: 'audio/jogar-mine-crias.mp3' },
  'Rock Brasileiro':         { arquivo: 'audio/rock-brasileiro.mp3' },
  'Indie Brasil':            { arquivo: 'audio/indie-brasil.mp3' },
  'Pink Floyd':              { arquivo: 'audio/pink-floyd.mp3' },
  'Kendrick Lamar':          { arquivo: 'audio/kendrick-lamar.mp3' },
  'Ritmos de Jazz':          { arquivo: 'audio/ritmos-de-jazz.mp3' },
  'Kanye West':              { arquivo: 'audio/kanye-west.mp3' },

  // Músicas da lista de MÚSICAS
  'Construção':              { arquivo: 'audio/construcao.mp3' },
  'Você':                    { arquivo: 'audio/voce.mp3' },
  'Apesar de Você':          { arquivo: 'audio/apesar-de-voce.mp3' },
  'O Descobridor':           { arquivo: 'audio/o-descobridor.mp3' },
  'Trem das Onze':           { arquivo: 'audio/trem-das-onze.mp3' }
};

// ===== ESTADO =====
const audio = new Audio();
let musicaAtual = null;
let timerInterval = null;

// ===== ELEMENTOS DO DOM =====
const busca = document.querySelector('.busca');
const playerImagem = document.querySelector('.player-info img');
const playerTitulo = document.querySelector('.player-info strong');
const playerSubtitulo = document.querySelector('.player-info span');
const playerBotao = document.querySelector('.play-principal');
const playerAnterior = document.querySelector('.player-controles button:first-child');
const playerProximo = document.querySelector('.player-controles button:last-child');
const barraProgresso = document.querySelector('.player-progresso input');
const tempoAtual = document.querySelector('.player-progresso span:first-child');
const tempoTotal = document.querySelector('.player-progresso span:last-child');
const volumeSlider = document.querySelector('.player-volume input');

// Bloco da 1ª fileira (vem do banco) e container do conteúdo estático
const playlistsServidor = document.getElementById('playlists-servidor');
const containerConteudo = document.getElementById('conteudo-categoria');

// ===== CATEGORIAS =====
const CATEGORIAS_LISTA = ['musicas', 'episodios', 'downloads'];

// ============================================
// RENDERIZAÇÃO (conteúdo estático do dados.js)
// ============================================

function nomeBonito(cat) {
  const nomes = {
    playlists: 'Playlists',
    musicas: 'Suas músicas',
    podcasts: 'Seus podcasts',
    albuns: 'Seus álbuns',
    downloads: 'Baixadas',
    episodios: 'Episódios salvos'
  };
  return nomes[cat] || cat;
}

function criarCard(item) {
  return `
    <article class="card">
      <img src="${item.img}" alt="${item.titulo}" />
      <h3>${item.titulo}</h3>
      <p>${item.sub}</p>
      <button class="play">▶</button>
    </article>
  `;
}

function criarItemLista(item, mostrarBaixado = false, tipo = '') {
  return `
    <li class="item-lista" data-tipo="${tipo}">
      <img src="${item.img}" alt="${item.titulo}" />
      <div class="info">
        <h3>${item.titulo}</h3>
        <p>${item.sub}</p>
      </div>
      <span class="duracao">${item.duracao || ''}</span>
      ${mostrarBaixado ? '<span class="icone-baixado">✔</span>' : ''}
      <button class="play-lista">▶</button>
    </li>
  `;
}

function criarSecaoCarrossel(secao) {
  return `
    <section class="secao">
      <header class="secao-header">
        <h2>${secao.titulo}</h2>
        <a href="#">Ver tudo</a>
      </header>
      <div class="carrossel">
        ${secao.itens.map(criarCard).join('')}
      </div>
    </section>
  `;
}

function renderizarCategoria(categoria) {
  const conteudo = dados[categoria];

  if (!conteudo || conteudo.length === 0) {
    containerConteudo.innerHTML = `<p class="vazio">Nada por aqui ainda.</p>`;
    return;
  }

  if (CATEGORIAS_LISTA.includes(categoria)) {
    const mostrarBaixado = categoria === 'downloads';
    const itensHTML = conteudo.map(i => criarItemLista(i, mostrarBaixado, categoria)).join('');

    containerConteudo.innerHTML = `
      <section class="secao">
        <header class="secao-header">
          <h2>${nomeBonito(categoria)}</h2>
        </header>
        <ul class="lista">${itensHTML}</ul>
      </section>
    `;
  } else {
    containerConteudo.innerHTML = conteudo.map(criarSecaoCarrossel).join('');
  }
}

// ============================================
// FILTROS
// ============================================

const filtros = document.querySelectorAll('.filtro');

function mostrarCategoria(cat) {
  // A 1ª fileira (banco) só aparece na aba PLAYLISTS
  if (playlistsServidor) playlistsServidor.hidden = (cat !== 'playlists');

  renderizarCategoria(cat);
  filtrarBusca();
}

filtros.forEach(filtro => {
  filtro.addEventListener('click', () => {
    filtros.forEach(f => f.classList.remove('ativo'));
    filtro.classList.add('ativo');
    mostrarCategoria(filtro.dataset.filtro);
  });
});

// ============================================
// BUSCA EM TEMPO REAL
// ============================================

function filtrarBusca() {
  const termo = busca.value.toLowerCase();

  document.querySelectorAll('.card, .item-lista').forEach(el => {
    const titulo = el.querySelector('h3').textContent.toLowerCase();
    const sub = el.querySelector('p').textContent.toLowerCase();
    el.style.display = (titulo.includes(termo) || sub.includes(termo)) ? '' : 'none';
  });
}

busca.addEventListener('input', filtrarBusca);

// ============================================
// CLIQUE NOS CARDS / ITENS (delegação de eventos:
// funciona tanto para o conteúdo do banco quanto para o estático)
// ============================================

document.addEventListener('click', (e) => {
  const item = e.target.closest('.card, .item-lista');
  if (!item) return;

  // Card com link (vem do banco): clicar no card abre a página da playlist.
  // O botão ▶ continua tocando a música normalmente.
  if (item.dataset.href && !e.target.closest('.play, .play-lista')) {
    window.location.href = item.dataset.href;
    return;
  }

  const botao = item.querySelector('.play, .play-lista');
  if (!botao) return;

  const titulo = item.querySelector('h3').textContent;
  const imagem = item.querySelector('img').src;
  const subtitulo = item.querySelector('p').textContent;
  const arquivo = item.dataset.arquivo || (musicas[titulo] && musicas[titulo].arquivo) || null;

  // Mesma música tocando → pausa
  if (musicaAtual === titulo && !audio.paused) {
    audio.pause();
    botao.textContent = '▶';
    playerBotao.textContent = '▶';
    clearInterval(timerInterval);
    return;
  }

  // Mesma música pausada → retoma
  if (musicaAtual === titulo && audio.paused && audio.src) {
    audio.play();
    botao.textContent = '⏸';
    playerBotao.textContent = '⏸';
    iniciarTimer();
    return;
  }

  // Nova música
  document.querySelectorAll('.play, .play-lista').forEach(b => b.textContent = '▶');
  tocarMusica(titulo, imagem, subtitulo, arquivo);
  botao.textContent = '⏸';
});

// ============================================
// PLAYER
// ============================================

function formatarTempo(segundos) {
  if (!segundos || isNaN(segundos)) return '0:00';
  const min = Math.floor(segundos / 60);
  const seg = Math.floor(segundos % 60);
  return `${min}:${seg.toString().padStart(2, '0')}`;
}

function iniciarTimer() {
  clearInterval(timerInterval);
  timerInterval = setInterval(() => {
    if (!audio.paused) {
      const atual = audio.currentTime;
      const total = audio.duration || 0;

      tempoAtual.textContent = formatarTempo(atual);
      if (total > 0) {
        barraProgresso.value = (atual / total) * 100;
      }
    }
  }, 500);
}

function atualizarInterface(titulo, imagemSrc, subtitulo) {
  playerTitulo.textContent = titulo;
  playerImagem.src = imagemSrc;
  playerSubtitulo.textContent = subtitulo;
  musicaAtual = titulo;
}

function tocarMusica(nomeMusica, imagemSrc, subtitulo, arquivo) {
  audio.pause();
  audio.currentTime = 0;

  atualizarInterface(nomeMusica, imagemSrc, subtitulo);

  // Se não tem arquivo, modo visual
  if (!arquivo) {
    playerBotao.textContent = '⏸';
    return;
  }

  audio.src = arquivo;
  audio.volume = volumeSlider.value / 100;

  audio.addEventListener('loadedmetadata', () => {
    tempoTotal.textContent = formatarTempo(audio.duration);
  }, { once: true });

  audio.addEventListener('ended', () => {
    playerBotao.textContent = '▶';
    barraProgresso.value = 0;
    tempoAtual.textContent = '0:00';
    clearInterval(timerInterval);
  }, { once: true });

  audio.play()
    .then(() => {
      playerBotao.textContent = '⏸';
      iniciarTimer();
    })
    .catch(() => {
      console.warn('Áudio não encontrado:', arquivo);
      playerBotao.textContent = '⏸';
    });
}

// ============================================
// CONTROLES DO PLAYER
// ============================================

playerBotao.addEventListener('click', () => {
  if (!musicaAtual) return;

  if (!audio.paused) {
    audio.pause();
    playerBotao.textContent = '▶';
    clearInterval(timerInterval);
  } else {
    audio.play();
    playerBotao.textContent = '⏸';
    iniciarTimer();
  }
});

playerAnterior.addEventListener('click', () => {
  if (!musicaAtual) return;
  audio.currentTime = 0;
  barraProgresso.value = 0;
  tempoAtual.textContent = '0:00';
});

playerProximo.addEventListener('click', () => {
  if (!musicaAtual) return;
  audio.currentTime = 0;
  barraProgresso.value = 0;
  tempoAtual.textContent = '0:00';
});

barraProgresso.addEventListener('input', (e) => {
  if (!audio.duration) return;
  audio.currentTime = (e.target.value / 100) * audio.duration;
});

volumeSlider.addEventListener('input', (e) => {
  audio.volume = e.target.value / 100;
});

// ============================================
// INICIALIZAÇÃO — começa na aba PLAYLISTS
// ============================================

mostrarCategoria('playlists');
