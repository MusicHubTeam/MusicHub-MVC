class MhAlbum3d extends HTMLElement {
    connectedCallback() {
        this.addEventListener('pointermove', this.inclinar);
        this.addEventListener('pointerleave', this.soltar);
    }

    inclinar = (evento) => {
        if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;

        const area = this.getBoundingClientRect();
        const x = (evento.clientX - area.left) / area.width - 0.5;
        const y = (evento.clientY - area.top) / area.height - 0.5;

        this.style.setProperty('--mouse-y', `${x * 16}deg`);
        this.style.setProperty('--mouse-x', `${-y * 12}deg`);
    };

    soltar = () => {
        this.style.setProperty('--mouse-y', '0deg');
        this.style.setProperty('--mouse-x', '0deg');
    };
}

customElements.define('mh-album-3d', MhAlbum3d);