/* Player global do MusicHub.
   - toca o mp3 com um <audio> (play/pause, progresso, volume);
   - fila: próxima, anterior, aleatório e repetir;
   - registra a reprodução no histórico (depois de 30 s ouvidos);
   - guarda fila, música e posição no localStorage: ao trocar de página o player continua de onde parou. */
(function () {
  const player = document.getElementById('player');
  if (!player) return;

  // Página aberta dentro do quadro: quem toca é o player da janela de fora (assim a música não para)
  const quadroPai = window.frameElement && window.frameElement.id === 'mh-quadro' && window.parent.mhPlayer;
  if (quadroPai) {
    document.documentElement.classList.add('em-quadro');
    document.addEventListener('click', function (e) { quadroPai.clique(e); });
    document.addEventListener('keydown', function (e) { quadroPai.tecla(e); });
    quadroPai.paginaAberta(window);
    return;
  }

  const CHAVE = 'mh_player';
  const RAIZ = (window.CAMINHO_ASSETS || '/imgs').replace(/\/imgs\/?$/, '');
  const ICONES = RAIZ + '/imgs/Shared/';
  const CAPA_PADRAO = RAIZ + '/imgs/albumpadrao.png';

  const $ = (id) => document.getElementById(id);
  const el = {
    capa: $('player-capa'),
    capaLink: $('player-capa-link'),
    favoritar: $('btn-favoritar'),
    info: player.querySelector('.player__info'),
    play: $('btn-play'),
    anterior: $('btn-anterior'),
    proxima: $('btn-proxima'),
    aleatorio: $('btn-aleatorio'),
    repetir: $('btn-repetir'),
    progresso: $('progresso'),
    atual: $('tempo-atual'),
    total: $('tempo-total'),
    volume: $('volume'),
    volumeIcone: $('volume-icon')
  };

  const audio = new Audio();
  audio.preload = 'metadata';

  // ===== Estado (vai para o localStorage) =====
  const estado = {
    fila: [],          // [{ id, titulo, capa, audio, duracao, artistas: [{ id, nome }] }]
    indice: -1,
    tocando: false,
    tempo: 0,
    aleatorio: false,
    repetir: 'off',    // off | all | one
    volume: 50,
    origem: '',
    contado: 0,        // id da música que já foi registrada no histórico (evita contar de novo ao trocar de página)
    historico: []      // índices já tocados (para o botão "anterior" no aleatório)
  };

  try {
    Object.assign(estado, JSON.parse(localStorage.getItem(CHAVE) || '{}'));
  } catch (e) { /* estado antigo inválido: começa do zero */ }

  function salvar() {
    try { localStorage.setItem(CHAVE, JSON.stringify(estado)); } catch (e) { /* cheio ou bloqueado */ }
  }

  const faixa = () => estado.fila[estado.indice] || null;

  // ===== Utilidades =====
  function formatar(segundos) {
    if (!isFinite(segundos) || segundos < 0) segundos = 0;
    const total = Math.floor(segundos);
    const h = Math.floor(total / 3600);
    const m = Math.floor((total % 3600) / 60);
    const s = String(total % 60).padStart(2, '0');
    return h ? h + ':' + String(m).padStart(2, '0') + ':' + s : m + ':' + s;
  }

  let avisoTimer = 0;
  function avisar(texto) {
    let aviso = $('player-aviso');
    if (!aviso) {
      aviso = document.createElement('div');
      aviso.id = 'player-aviso';
      aviso.setAttribute('role', 'status');
      aviso.style.cssText = 'position:fixed;left:50%;bottom:120px;transform:translateX(-50%);z-index:9999;' +
        'padding:10px 18px;border-radius:999px;background:rgba(20,20,28,.92);color:#fff;font-size:13px;' +
        'box-shadow:0 8px 24px rgba(0,0,0,.4);transition:opacity .25s;';
      document.body.appendChild(aviso);
    }
    aviso.textContent = texto;
    aviso.style.opacity = '1';
    clearTimeout(avisoTimer);
    avisoTimer = setTimeout(() => { aviso.style.opacity = '0'; }, 4000);
  }

  // ===== Tela =====
  function mostrarFaixa() {
    const f = faixa();

    el.capa.src = f && f.capa ? f.capa : CAPA_PADRAO;
    // a capa (e o nome) do player são o caminho para a tela da música
    if (el.capaLink) {
      if (f) el.capaLink.href = RAIZ + '/playing/' + f.id;
      else el.capaLink.removeAttribute('href');
    }

    el.info.textContent = '';
    if (f) {
      const titulo = document.createElement('a');
      titulo.className = 'player__titulo';
      titulo.id = 'player-titulo';
      titulo.href = RAIZ + '/playing/' + f.id;
      titulo.textContent = f.titulo;
      el.info.appendChild(titulo);

      if (f.artistas && f.artistas.length) {
        const artistas = document.createElement('span');
        artistas.className = 'player__artistas';
        artistas.id = 'player-artista';
        f.artistas.forEach((a, i) => {
          const link = document.createElement('a');
          link.className = 'player__artista';
          link.href = RAIZ + '/Artista/Perfil/' + a.id;
          link.textContent = a.nome;
          artistas.appendChild(link);
          if (i < f.artistas.length - 1) artistas.appendChild(document.createTextNode(', '));
        });
        el.info.appendChild(artistas);
      }
    } else {
      const vazio = document.createElement('span');
      vazio.className = 'player__titulo';
      vazio.id = 'player-titulo';
      vazio.textContent = 'Nenhuma música tocando';
      el.info.appendChild(vazio);
    }

    buscarCurtida();

    const duracao = audio.duration && isFinite(audio.duration) ? audio.duration : (f ? f.duracao : 0);
    el.progresso.max = Math.max(1, Math.floor(duracao));
    el.progresso.value = 0;
    el.atual.textContent = '0:00';
    el.total.textContent = formatar(duracao);

    if ('mediaSession' in navigator && f) {
      navigator.mediaSession.metadata = new MediaMetadata({
        title: f.titulo,
        artist: (f.artistas || []).map((a) => a.nome).join(', '),
        artwork: f.capa ? [{ src: f.capa }] : []
      });
    }
  }

  // ===== Músicas da página: clicar toca aqui mesmo, sem abrir a tela da música =====
  // devolve o id se o link aponta para /playing/{id}
  function idDoLink(link) {
    const prefixo = (RAIZ + '/playing/').toLowerCase();
    const caminho = link.pathname.toLowerCase();
    if (link.origin !== window.location.origin || !caminho.startsWith(prefixo)) return 0;
    return Number(caminho.slice(prefixo.length)) || 0;
  }

  // troca o play por pause na música que está tocando
  function marcarNaPagina(doc) {
    const atual = faixa();
    (doc || documentoVisivel()).querySelectorAll('a[href*="/playing/"]').forEach(function (link) {
      if (player.contains(link)) return;
      const ehAtual = !!atual && idDoLink(link) === atual.id;
      link.classList.toggle('tocando-agora', ehAtual);
      link.querySelectorAll('i.fa-play, i.fa-pause').forEach(function (icone) {
        icone.classList.toggle('fa-pause', ehAtual && estado.tocando);
        icone.classList.toggle('fa-play', !(ehAtual && estado.tocando));
      });
    });
  }

  function cliqueNaPagina(e) {
    if (e.defaultPrevented || e.button !== 0 || e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) return;

    const link = e.target.closest && e.target.closest('a[href]');
    if (!link) return;

    // links do player e links comuns abrem a tela; os de música tocam aqui mesmo
    const id = player.contains(link) ? 0 : idDoLink(link);
    if (!id) {
      mandarProQuadro(link);
      return;
    }
    e.preventDefault();

    const params = new URLSearchParams(link.search);
    const origem = params.get('origem') || '';
    const oid = params.get('oid') || '';

    const atual = faixa();
    if (atual && atual.id === id) {
      if (origem && estado.origem !== origem + ':' + oid) carregarFila(id, origem, oid, false);
      alternar();
      return;
    }
    carregarFila(id, origem, oid, true).then(function () { seguirNaTela(faixa()); });
  }
  document.addEventListener('click', cliqueNaPagina);

  // ===== Coração =====
  function mostrarCurtida(curtida) {
    if (!el.favoritar) return;
    el.favoritar.setAttribute('aria-pressed', String(curtida));
    el.favoritar.setAttribute('aria-label', curtida ? 'Descurtir' : 'Curtir');
    el.favoritar.title = curtida ? 'Descurtir' : 'Curtir';
    el.favoritar.querySelector('img').src = ICONES + (curtida ? 'icon-favoritar.svg' : 'icon-favoritar-vazio.svg');
  }

  async function buscarCurtida() {
    const f = faixa();
    if (!el.favoritar) return;
    el.favoritar.hidden = !f;
    mostrarCurtida(false);
    if (!f) return;
    try {
      const resposta = await fetch(RAIZ + '/player/curtida?id=' + f.id, { credentials: 'same-origin' });
      if (!resposta.ok) return;
      const dados = await resposta.json();
      if (faixa() && faixa().id === f.id) mostrarCurtida(dados.curtida);
    } catch (e) { /* sem rede: fica vazio */ }
  }

  async function alternarCurtida() {
    const f = faixa();
    if (!f) return;
    el.favoritar.disabled = true;
    try {
      const resposta = await fetch(RAIZ + '/player/curtida', {
        method: 'POST',
        credentials: 'same-origin',
        headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': tokenAntiforgery() },
        body: JSON.stringify({ idMusica: f.id })
      });
      if (!resposta.ok) throw new Error('curtida');
      const dados = await resposta.json();
      if (faixa() && faixa().id === f.id) mostrarCurtida(dados.curtida);
      avisar(dados.curtida ? 'Adicionada às Músicas Curtidas.' : 'Removida das Músicas Curtidas.');
    } catch (e) {
      avisar('Não consegui curtir essa música.');
    } finally {
      el.favoritar.disabled = false;
    }
  }

  function mostrarBotaoPlay() {
    marcarNaPagina();
    const img = el.play.querySelector('img');
    if (img) img.src = ICONES + (estado.tocando ? 'icon-pause.svg' : 'icon-play.svg');
    el.play.setAttribute('aria-label', estado.tocando ? 'Pausar' : 'Tocar');
    if ('mediaSession' in navigator) navigator.mediaSession.playbackState = estado.tocando ? 'playing' : 'paused';
  }

  function mostrarModos() {
    el.aleatorio.setAttribute('aria-pressed', String(estado.aleatorio));
    el.repetir.setAttribute('aria-pressed', String(estado.repetir !== 'off'));
    el.repetir.dataset.modo = estado.repetir;
    el.repetir.setAttribute('aria-label',
      estado.repetir === 'one' ? 'Repetir esta música' : estado.repetir === 'all' ? 'Repetir a fila' : 'Repetir');
  }

  function mostrarVolume() {
    el.volume.value = estado.volume;
    audio.volume = estado.volume / 100;
    const icone = estado.volume === 0 ? 'icon-volume-off.svg' : estado.volume < 50 ? 'icon-volume.svg' : 'icon-volume-max.svg';
    el.volumeIcone.src = ICONES + icone;
  }

  // ===== Reprodução =====
  let contagem = { id: 0, enviado: false };

  function tocar(indice, opcoes) {
    const o = Object.assign({ tempo: 0, iniciar: true }, opcoes);
    const f = estado.fila[indice];
    if (!f) return;

    estado.indice = indice;
    estado.tempo = o.tempo;
    estado.tocando = o.iniciar;
    // recomeçando do zero conta de novo; retomando de onde parou, só se ainda não contou
    if (o.tempo === 0) estado.contado = 0;
    contagem = { id: f.id, enviado: o.tempo > 0 && estado.contado === f.id };

    audio.src = f.audio;
    if (o.tempo > 0) {
      audio.addEventListener('loadedmetadata', function () { audio.currentTime = o.tempo; }, { once: true });
    }

    mostrarFaixa();
    mostrarBotaoPlay();
    salvar();

    if (o.iniciar) {
      audio.play().catch(function () {
        // o navegador bloqueou o início automático: fica pausado até o usuário apertar play
        estado.tocando = false;
        mostrarBotaoPlay();
        salvar();
      });
    }
  }

  function alternar() {
    if (!faixa()) {
      avisar('Escolha uma música para tocar.');
      return;
    }
    if (audio.paused) audio.play().catch(function () { avisar('Não consegui tocar essa música.'); });
    else audio.pause();
  }

  function proximoIndice(automatico) {
    const n = estado.fila.length;
    if (n === 0) return -1;
    if (automatico && estado.repetir === 'one') return estado.indice;
    if (estado.aleatorio && n > 1) {
      let i;
      do { i = Math.floor(Math.random() * n); } while (i === estado.indice);
      return i;
    }
    if (estado.indice + 1 < n) return estado.indice + 1;
    return estado.repetir === 'all' || !automatico ? 0 : -1;
  }

  // ===== Quadro: troca de tela sem recarregar o player =====
  const NOME_QUADRO = 'mh-quadro';
  let quadro = null;        // iframe que mostra as outras telas enquanto a música toca
  let urlOriginal = '';

  // a janela/documento que o usuário está vendo
  const janelaVisivel = () => (quadro && quadro.contentWindow) || window;
  const documentoVisivel = () => janelaVisivel().document;

  function abrirQuadro() {
    if (quadro) return;
    urlOriginal = window.location.pathname + window.location.search;
    quadro = document.createElement('iframe');
    quadro.id = NOME_QUADRO;
    quadro.name = NOME_QUADRO;
    quadro.title = 'MusicHub';
    quadro.hidden = true; // aparece quando a primeira tela terminar de carregar
    document.body.appendChild(quadro);

    let primeira = true;
    quadro.addEventListener('load', function () {
      let destino;
      try {
        destino = quadro.contentWindow.location;
        if (destino.href === 'about:blank') return;
      } catch (e) { return; }

      // telas sem player (login, por exemplo) abrem na janela inteira
      if (!quadro.contentDocument.getElementById('player')) {
        window.location.href = destino.href;
        return;
      }

      const url = destino.pathname + destino.search;
      document.body.appendChild(player); // fica por cima do quadro
      document.body.classList.add('com-quadro');
      quadro.hidden = false;
      document.title = quadro.contentDocument.title;
      if (primeira) window.history.pushState(null, '', url);
      else window.history.replaceState(null, '', url);
      primeira = false;
    });
  }

  function fecharQuadro() {
    if (!quadro) return;
    quadro.remove();
    quadro = null;
    document.body.classList.remove('com-quadro');
  }

  // botão "voltar" até a tela onde o quadro começou
  window.addEventListener('popstate', function () {
    if (quadro && window.location.pathname + window.location.search === urlOriginal) fecharQuadro();
  });

  function navegar(url) {
    if (quadro) quadro.contentWindow.location.href = url;
    else if (estado.tocando) { abrirQuadro(); quadro.src = url; }
    else window.location.href = url;
  }

  // com música tocando, links e formulários passam a abrir no quadro
  function mandarProQuadro(link) {
    if (!quadro && !estado.tocando) return;
    if (link.target && link.target !== '_self') return;
    if (link.origin !== window.location.origin || link.hasAttribute('download')) return;
    if (link.pathname === window.location.pathname && link.hash) return;
    abrirQuadro();
    link.target = NOME_QUADRO;
  }

  document.addEventListener('submit', function (e) {
    const form = e.target;
    if (e.defaultPrevented || (!quadro && !estado.tocando)) return;
    if (form.target && form.target !== '_self') return;
    abrirQuadro();
    form.target = NOME_QUADRO;
  });

  // se estiver na tela da música, ela acompanha a faixa que passou a tocar
  function seguirNaTela(f) {
    const pagina = documentoVisivel().querySelector('main.musica[data-id-musica]');
    if (pagina && f && Number(pagina.dataset.idMusica) !== f.id) {
      salvar();
      navegar(RAIZ + '/playing/' + f.id);
    }
  }

  function proxima(automatico) {
    const i = proximoIndice(automatico);
    if (i < 0) {
      // acabou a fila
      estado.tocando = false;
      estado.tempo = 0;
      audio.pause();
      audio.currentTime = 0;
      mostrarBotaoPlay();
      salvar();
      return;
    }
    if (i !== estado.indice) estado.historico.push(estado.indice);
    if (estado.historico.length > 50) estado.historico.shift();
    tocar(i);
    seguirNaTela(faixa());
  }

  function anterior() {
    if (!faixa()) return;
    if (audio.currentTime > 3) {
      audio.currentTime = 0;
      return;
    }
    let i = -1;
    if (estado.historico.length) i = estado.historico.pop();
    else if (estado.indice > 0) i = estado.indice - 1;

    if (i < 0 || i >= estado.fila.length) {
      audio.currentTime = 0;
      return;
    }
    tocar(i);
    seguirNaTela(faixa());
  }

  // ===== Histórico =====
  function tokenAntiforgery() {
    const meta = document.querySelector('meta[name="request-verification-token"]');
    return meta ? meta.content : '';
  }

  function registrarReproducao(id) {
    fetch(RAIZ + '/player/reproduzida', {
      method: 'POST',
      credentials: 'same-origin',
      headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': tokenAntiforgery() },
      body: JSON.stringify({ idMusica: id })
    }).catch(function () { /* sem rede: ignora, não atrapalha a música */ });
  }

  // ===== Eventos do áudio =====
  let ultimoSalvo = 0;
  let arrastando = false;

  audio.addEventListener('play', function () { estado.tocando = true; mostrarBotaoPlay(); salvar(); });
  audio.addEventListener('pause', function () {
    // o "pause" que o navegador dispara no fim da faixa não conta
    if (audio.ended) return;
    estado.tocando = false;
    mostrarBotaoPlay();
    estado.tempo = audio.currentTime;
    salvar();
  });

  audio.addEventListener('loadedmetadata', function () {
    if (!isFinite(audio.duration)) return;
    el.progresso.max = Math.max(1, Math.floor(audio.duration));
    el.total.textContent = formatar(audio.duration);
  });

  audio.addEventListener('timeupdate', function () {
    estado.tempo = audio.currentTime;
    if (!arrastando) el.progresso.value = Math.floor(audio.currentTime);
    el.atual.textContent = formatar(audio.currentTime);

    // conta como "ouvida" depois de 30 s (ou metade, nas músicas curtas)
    const f = faixa();
    if (f && !contagem.enviado && contagem.id === f.id) {
      const duracao = isFinite(audio.duration) ? audio.duration : f.duracao;
      const limite = duracao > 0 ? Math.min(30, duracao / 2) : 30;
      if (audio.currentTime >= limite) {
        contagem.enviado = true;
        estado.contado = f.id;
        salvar();
        registrarReproducao(f.id);
      }
    }

    const agora = Date.now();
    if (agora - ultimoSalvo > 1000) {
      ultimoSalvo = agora;
      salvar();
    }
  });

  audio.addEventListener('ended', function () { proxima(true); });

  audio.addEventListener('error', function () {
    const f = faixa();
    if (!f) return;
    estado.tocando = false;
    mostrarBotaoPlay();
    avisar('Não consegui tocar "' + f.titulo + '".');
  });

  window.addEventListener('pagehide', function () {
    estado.tempo = audio.currentTime || estado.tempo;
    salvar();
  });

  // ===== Controles =====
  el.play.addEventListener('click', alternar);
  if (el.favoritar) el.favoritar.addEventListener('click', alternarCurtida);
  el.proxima.addEventListener('click', function () { proxima(false); });
  el.anterior.addEventListener('click', anterior);

  el.aleatorio.addEventListener('click', function () {
    estado.aleatorio = !estado.aleatorio;
    mostrarModos();
    salvar();
  });

  el.repetir.addEventListener('click', function () {
    estado.repetir = estado.repetir === 'off' ? 'all' : estado.repetir === 'all' ? 'one' : 'off';
    mostrarModos();
    salvar();
  });

  el.progresso.addEventListener('pointerdown', function () { arrastando = true; });
  el.progresso.addEventListener('pointerup', function () { arrastando = false; });
  el.progresso.addEventListener('input', function () {
    el.atual.textContent = formatar(Number(el.progresso.value));
    if (faixa()) audio.currentTime = Number(el.progresso.value);
  });

  el.volume.addEventListener('input', function () {
    estado.volume = Number(el.volume.value);
    mostrarVolume();
    salvar();
  });

  el.volumeIcone.addEventListener('click', function () {
    estado.volume = estado.volume === 0 ? 50 : 0;
    mostrarVolume();
    salvar();
  });

  function teclaNaPagina(e) {
    // barra de espaço pausa/toca, menos quando está digitando
    const alvo = e.target;
    const digitando = alvo && (alvo.tagName === 'INPUT' || alvo.tagName === 'TEXTAREA' || alvo.tagName === 'SELECT' || alvo.isContentEditable);
    if (e.code === 'Space' && !digitando && faixa()) {
      e.preventDefault();
      alternar();
    }
  }
  document.addEventListener('keydown', teclaNaPagina);

  if ('mediaSession' in navigator) {
    navigator.mediaSession.setActionHandler('play', alternar);
    navigator.mediaSession.setActionHandler('pause', alternar);
    navigator.mediaSession.setActionHandler('nexttrack', function () { proxima(false); });
    navigator.mediaSession.setActionHandler('previoustrack', anterior);
    navigator.mediaSession.setActionHandler('seekto', function (d) { if (d.seekTime != null) audio.currentTime = d.seekTime; });
  }

  // ===== Fila vinda do servidor =====
  async function carregarFila(id, origem, oid, reiniciar) {
    const params = new URLSearchParams({ id: String(id) });
    if (origem) params.set('origem', origem);
    if (oid) params.set('oid', oid);

    try {
      const resposta = await fetch(RAIZ + '/player/fila?' + params, { credentials: 'same-origin' });
      if (!resposta.ok) throw new Error('fila');
      const dados = await resposta.json();

      if (dados.erro) {
        avisar(dados.erro);
        return;
      }

      estado.fila = dados.faixas;
      estado.historico = [];
      estado.origem = (origem || '') + ':' + (oid || '');

      if (reiniciar) tocar(dados.indice);
      else { estado.indice = dados.indice; salvar(); }
    } catch (e) {
      avisar('Não consegui carregar a música.');
    }
  }

  // A tela /playing/{id} começa a tocar a música dela
  function iniciarPelaPagina(janela) {
    janela = janela || window;
    const pagina = janela.document.querySelector('main.musica[data-id-musica]');
    if (!pagina) return;

    const id = Number(pagina.dataset.idMusica);
    if (!id) return;

    const params = new URLSearchParams(janela.location.search);
    const origem = params.get('origem') || '';
    const oid = params.get('oid') || '';

    const atual = faixa();
    if (atual && atual.id === id) {
      // já é a música tocando: só atualiza a fila se veio de outra lista
      if (origem && estado.origem !== origem + ':' + oid) carregarFila(id, origem, oid, false);
      return;
    }
    carregarFila(id, origem, oid, true);
  }

  // o que as telas abertas no quadro podem pedir ao player
  window.mhPlayer = {
    clique: cliqueNaPagina,
    tecla: teclaNaPagina,
    paginaAberta: function (janela) {
      marcarNaPagina(janela.document);
      iniciarPelaPagina(janela);
    }
  };

  // ===== Início =====
  mostrarModos();
  mostrarVolume();

  if (faixa()) {
    // volta de onde parou (se o navegador deixar, continua tocando)
    tocar(estado.indice, { tempo: estado.tempo, iniciar: estado.tocando });
  } else {
    mostrarFaixa();
    mostrarBotaoPlay();
  }

  iniciarPelaPagina();
})();
