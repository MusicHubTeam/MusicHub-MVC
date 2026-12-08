class MhAlbum3d extends HTMLElement {
  static get observedAttributes() {
    return ['src', 'alt'];
  }

  connectedCallback() {
    if (!this.querySelector('.album3d')) {
      this.innerHTML = `
        <div class="album3d">
          <img class="album3d__face album3d__frente" alt="">
          <div class="album3d__face album3d__tras"></div>
          <div class="album3d__face album3d__direita"></div>
          <div class="album3d__face album3d__topo"></div>
          <div class="album3d__face album3d__base"></div>
        </div>
      `;
    }

    // Escuta o movimento em toda a tela/documento
    document.addEventListener('pointermove', this.inclinar);
    document.addEventListener('pointerleave', this.soltar);
    // Opcional: reseta se a aba perder o foco
    window.addEventListener('blur', this.soltar);

    this.atualizar();
  }

  disconnectedCallback() {
    document.removeEventListener('pointermove', this.inclinar);
    document.removeEventListener('pointerleave', this.soltar);
    window.removeEventListener('blur', this.soltar);
  }

  attributeChangedCallback() {
    if (this.isConnected) this.atualizar();
  }

  get imagem() {
    return this.querySelector('.album3d__frente');
  }

  atualizar() {
    const img = this.imagem;
    if (!img) return;

    const src = this.getAttribute('src');
    if (src && img.getAttribute('src') !== src) img.src = src;
    img.alt = this.getAttribute('alt') || '';

    if (this.hasAttribute('data-cor-dinamica')) {
      img.dataset.corDinamica = '';
      if (this.dataset.saturacaoMinima) {
        img.dataset.saturacaoMinima = this.dataset.saturacaoMinima;
      }
    }

    this.style.setProperty('--capa', src ? `url("${src}")` : 'none');
  }

  inclinar = (evento) => {
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;

    // Usa a tela inteira como referência em vez do retângulo do componente
    const largura = window.innerWidth || 1;
    const altura = window.innerHeight || 1;

    const x = evento.clientX / largura - 0.5;
    const y = evento.clientY / altura - 0.5;

    this.style.setProperty('--mouse-y', `${x * 16}deg`);
    this.style.setProperty('--mouse-x', `${-y * 12}deg`);
  };

  soltar = () => {
    this.style.setProperty('--mouse-y', '0deg');
    this.style.setProperty('--mouse-x', '0deg');
  };
}

customElements.define('mh-album-3d', MhAlbum3d);