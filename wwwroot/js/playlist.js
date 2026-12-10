let filaPlaylist = [];
let indiceAtual = 0;

document.addEventListener("DOMContentLoaded", () => {
    const btnPlay = document.getElementById("btnPlayPlaylist");
    const audioPlayer = document.querySelector("audio");

    if (!btnPlay) return;

    btnPlay.addEventListener("click", async () => {
        const playlistId = btnPlay.getAttribute("data-playlist-id");

        // Se já carregou essa playlist, apenas alterna entre Play e Pause
        if (filaPlaylist.length > 0 && audioPlayer) {
            if (audioPlayer.paused) {
                audioPlayer.play();
                atualizarTextoBotao(btnPlay, "Pausar");
            } else {
                audioPlayer.pause();
                atualizarTextoBotao(btnPlay, "Play");
            }
            return;
        }

        // Busca as músicas da playlist no Controller
        try {
            const resposta = await fetch(`/Playlist/TocarPlaylist?id=${playlistId}`);
            if (!resposta.ok) {
                alert("Esta playlist ainda não possui músicas.");
                return;
            }

            filaPlaylist = await resposta.json();
            indiceAtual = 0;
            tocarFaixa(indiceAtual, btnPlay);
        } catch (erro) {
            console.error("Erro ao carregar a playlist:", erro);
        }
    });
});

function tocarFaixa(indice, btnPlay) {
    const musica = filaPlaylist[indice];
    const audioPlayer = document.querySelector("audio");

    if (!musica || !audioPlayer) return;

    audioPlayer.src = musica.arquivo;
    audioPlayer.play();
    atualizarTextoBotao(btnPlay, "Pausar");

    // Quando a faixa terminar, passa para a próxima da lista
    audioPlayer.onended = () => {
        indiceAtual++;
        if (indiceAtual < filaPlaylist.length) {
            tocarFaixa(indiceAtual, btnPlay);
        } else {
            indiceAtual = 0;
            atualizarTextoBotao(btnPlay, "Play");
        }
    };
}

function atualizarTextoBotao(botao, texto) {
    const span = botao.querySelector("span");
    if (span) span.textContent = texto;
}
