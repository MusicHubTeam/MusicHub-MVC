document.addEventListener("DOMContentLoaded", function () {

  // 4. Clique no botão Play da playlist
  const btnPlay = document.getElementById("btnPlayPlaylist");

  if (btnPlay) {
    btnPlay.addEventListener("click", function () {
      // Verifica se existem linhas de música na tabela (ignorando a linha de aviso vazia)
      const linhasMusicas = document.querySelectorAll(".tabela tbody tr .tabela__musica");

      if (linhasMusicas.length === 0) {
        alert("Não há músicas nesta playlist ainda.");
        return;
      }

      // Se houver músicas, inicia a reprodução da primeira faixa
      console.log("Tocando playlist ID:", btnPlay.dataset.playlistId);
    });
  }

  // 3. Controle da aba/modal de Criar Playlist
  const btnAbrirModal = document.getElementById("btnAbrirModalCriar");
  const btnFecharModal = document.getElementById("btnFecharModalCriar");
  const btnFecharModalX = document.getElementById("btnFecharModalX");
  const modalCriar = document.getElementById("modalCriarPlaylist");

  if (btnAbrirModal && modalCriar) {
    btnAbrirModal.addEventListener("click", function () {
      if (menuOpcoes) menuOpcoes.style.display = "none"; // Fecha o menuzinho de 3 tracinhos
      modalCriar.style.display = "grid";
    });
  }

  function fecharModalCriar() {
    if (modalCriar) modalCriar.style.display = "none";
  }

  if (btnFecharModal) btnFecharModal.addEventListener("click", fecharModalCriar);
  if (btnFecharModalX) btnFecharModalX.addEventListener("click", fecharModalCriar);

  // Fecha se clicar na área escura fora da caixinha
  if (modalCriar) {
    modalCriar.addEventListener("click", function (e) {
      if (e.target === modalCriar) fecharModalCriar();
    });
  }
  // 1. Controle do menu dropdown (Nova / Editar / Excluir playlist)
  const btnMenu = document.getElementById("btnMenuPlaylist");
  const menuOpcoes = document.getElementById("menuOpcoesPlaylist");

  if (btnMenu && menuOpcoes) {
    btnMenu.addEventListener("click", function (e) {
      e.stopPropagation();
      menuOpcoes.style.display = menuOpcoes.style.display === "block" ? "none" : "block";
    });

    document.addEventListener("click", function () {
      menuOpcoes.style.display = "none";
    });
  }

  // 2. Cor de fundo dinâmica pela capa da 1ª música
  const imgCapa = document.getElementById("capaPrimeiraMusica");
  if (!imgCapa || imgCapa.src.includes("logo-hub.svg")) return;

  function extrairEAplicarCor() {
    try {
      const canvas = document.createElement("canvas");
      const ctx = canvas.getContext("2d");
      canvas.width = 50;
      canvas.height = 50;
      ctx.drawImage(imgCapa, 0, 0, 50, 50);

      const pixels = ctx.getImageData(0, 0, 50, 50).data;
      let r = 0, g = 0, b = 0, total = 0;

      for (let i = 0; i < pixels.length; i += 4) {
        if (pixels[i + 3] < 128) continue;
        r += pixels[i];
        g += pixels[i + 1];
        b += pixels[i + 2];
        total++;
      }

      if (total === 0) return;
      r = Math.round(r / total);
      g = Math.round(g / total);
      b = Math.round(b / total);

      document.body.style.background = `linear-gradient(180deg, rgb(${r}, ${g}, ${b}) 0%, rgb(${Math.round(r * 0.45)}, ${Math.round(g * 0.45)}, ${Math.round(b * 0.55)}) 100%)`;
    } catch (erro) {
      console.warn("Não foi possível ler a cor da capa:", erro);
    }
  }

  if (imgCapa.complete && imgCapa.naturalWidth > 0) {
    extrairEAplicarCor();
  } else {
    imgCapa.addEventListener("load", extrairEAplicarCor);
  }
});

const modalEditar = document.getElementById("modalEditarPlaylist");
const btnAbrirEditar = document.getElementById("btnAbrirModalEditar");
const btnFecharEditar = document.getElementById("btnFecharModalEditar");
const btnFecharEditarX = document.getElementById("btnFecharModalEditarX");

if (btnAbrirEditar && modalEditar) {
  btnAbrirEditar.addEventListener("click", () => {
    modalEditar.style.display = "grid";
  });
}

[btnFecharEditar, btnFecharEditarX].forEach(btn => {
  if (btn && modalEditar) {
    btn.addEventListener("click", () => {
      modalEditar.style.display = "none";
    });
  }
});

