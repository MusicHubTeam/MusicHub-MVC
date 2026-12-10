// MusicHub · Editar perfil
(() => {
    "use strict";

    const TAMANHO_MAX_FOTO = 5 * 1024 * 1024;
    const TIPOS_FOTO = ["image/jpeg", "image/png", "image/webp"];

    // Selects com bandeira: troca a bandeira (flag-icons) e o "(+55)" do telefone
    document.querySelectorAll("[data-select-bandeira]").forEach((select) => {
        const wrapper = select.closest(".select-bandeira");
        const bandeira = wrapper?.querySelector("[data-bandeira]");
        const ddiTexto = select.closest(".campo-telefone")?.querySelector("[data-ddi-texto]");

        select.addEventListener("change", () => {
            if (bandeira) {
                bandeira.className = bandeira.className.replace(/\bfi-[a-z]{2}\b/, "");
                bandeira.classList.add(`fi-${select.value.toLowerCase()}`);
            }
            const ddi = select.selectedOptions[0]?.dataset.ddi;
            if (ddiTexto && ddi) ddiTexto.textContent = `(+${ddi})`;
            atualizarMascara();
        });
    });

    // Máscara do telefone brasileiro: (11) 91234-5678
    const telefone = document.querySelector("[data-mascara-telefone]");
    const paisTelefone = document.querySelector("#PaisTelefone");

    function formatarBr(digitos) {
        const d = digitos.slice(0, 11);
        if (d.length <= 2) return d.length ? `(${d}` : "";
        if (d.length <= 6) return `(${d.slice(0, 2)}) ${d.slice(2)}`;
        if (d.length <= 10) return `(${d.slice(0, 2)}) ${d.slice(2, 6)}-${d.slice(6)}`;
        return `(${d.slice(0, 2)}) ${d.slice(2, 7)}-${d.slice(7)}`;
    }

    function atualizarMascara() {
        if (!telefone) return;
        const digitos = telefone.value.replace(/\D/g, "");
        telefone.value = paisTelefone?.value === "BR" ? formatarBr(digitos) : digitos.slice(0, 15);
    }

    telefone?.addEventListener("input", atualizarMascara);
    atualizarMascara();

    // Foto de perfil: pré-visualização antes de salvar
    const inputFoto = document.querySelector("[data-foto-input]");
    const preview = document.querySelector("[data-foto-preview]");
    const erroFoto = document.querySelector("[data-foto-erro]");
    const fotoOriginal = preview?.src;

    inputFoto?.addEventListener("change", () => {
        const arquivo = inputFoto.files?.[0];
        if (erroFoto) erroFoto.textContent = "";
        if (!arquivo || !preview) return;

        let erro = "";
        if (!TIPOS_FOTO.includes(arquivo.type)) erro = "Envie uma imagem JPG, PNG ou WEBP.";
        else if (arquivo.size > TAMANHO_MAX_FOTO) erro = "A foto pode ter no máximo 5 MB.";

        if (erro) {
            if (erroFoto) erroFoto.textContent = erro;
            inputFoto.value = "";
            preview.src = fotoOriginal;
            return;
        }

        preview.src = URL.createObjectURL(arquivo);
    });

    // Aviso "salvo com sucesso" some sozinho
    const aviso = document.querySelector(".perfil-aviso");
    if (aviso) {
        setTimeout(() => aviso.classList.add("perfil-aviso--saindo"), 3500);
        aviso.addEventListener("transitionend", () => aviso.remove());
    }
})();
