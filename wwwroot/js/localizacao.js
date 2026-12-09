// MusicHub · Perfil > Localização
// Busca de endereço (Nominatim/OpenStreetMap + ViaCEP), mapa (Leaflet) e
// preenchimento dos campos ocultos que o formulário envia ao servidor.
(() => {
    "use strict";

    const form = document.querySelector("[data-form-localizacao]");
    if (!form) return;

    const NOMINATIM = "https://nominatim.openstreetmap.org";
    const CENTRO_PADRAO = [-14.235, -51.9253]; // Brasil
    const ZOOM_PADRAO = 4;
    const ZOOM_LOCAL = 16;
    const REGEX_CEP = /^\d{5}-?\d{3}$/;

    const input = form.querySelector("[data-busca-input]");
    const botaoBuscar = form.querySelector("[data-busca-botao]");
    const lista = form.querySelector("[data-busca-resultados]");
    const status = form.querySelector("[data-busca-status]");
    const mapaEl = form.querySelector("[data-mapa]");
    const leafletEl = form.querySelector("[data-mapa-leaflet]");
    const pinoFallback = form.querySelector("[data-mapa-pino]");
    const textoEndereco = form.querySelector("[data-endereco-texto]");
    const textoDetalhes = form.querySelector("[data-detalhes-texto]");
    const erroEndereco = form.querySelector("[data-endereco-erro]");

    const campo = (nome) => form.querySelector(`[data-campo="${nome}"]`);

    let resultados = [];
    let indiceAtivo = -1;
    let buscaAtual = null;

    // ------------------------------------------------------------------
    // Mapa
    // ------------------------------------------------------------------
    let mapa = null;
    let marcador = null;

    function iniciarMapa() {
        if (!window.L || !leafletEl) return;

        const lat = parseFloat(mapaEl.dataset.lat);
        const lng = parseFloat(mapaEl.dataset.lng);
        const temLocal = Number.isFinite(lat) && Number.isFinite(lng);

        mapa = L.map(leafletEl, { scrollWheelZoom: false })
            .setView(temLocal ? [lat, lng] : CENTRO_PADRAO, temLocal ? ZOOM_LOCAL : ZOOM_PADRAO);

        L.tileLayer("https://{s}.basemaps.cartocdn.com/dark_all/{z}/{x}/{y}{r}.png", {
            maxZoom: 19,
            subdomains: "abcd",
            attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> &copy; <a href="https://carto.com/attributions">CARTO</a>'
        }).addTo(mapa);

        mapaEl.classList.add("localizacao-mapa--com-leaflet");
        if (temLocal) moverMarcador(lat, lng, false);

        // Clicar no mapa escolhe aquele ponto
        mapa.on("click", async (e) => {
            moverMarcador(e.latlng.lat, e.latlng.lng, false);
            definirStatus("Buscando endereço deste ponto...");
            try {
                const local = await enderecoDoPonto(e.latlng.lat, e.latlng.lng);
                aplicarLocal(local, { mover: false });
                definirStatus("");
            } catch {
                definirStatus("Não foi possível identificar o endereço deste ponto.", true);
            }
        });
    }

    function moverMarcador(lat, lng, centralizar = true) {
        if (!mapa) {
            if (pinoFallback) pinoFallback.hidden = false;
            return;
        }
        const icone = L.divIcon({
            className: "",
            html: '<span class="localizacao-pino"></span>',
            iconSize: [46, 46],
            iconAnchor: [23, 23]
        });
        if (marcador) marcador.setLatLng([lat, lng]);
        else marcador = L.marker([lat, lng], { icon: icone, keyboard: false }).addTo(mapa);
        if (centralizar) mapa.setView([lat, lng], ZOOM_LOCAL);
    }

    // ------------------------------------------------------------------
    // Busca
    // ------------------------------------------------------------------
    async function buscar() {
        const termo = input.value.trim();
        fecharLista();
        if (termo.length < 3) {
            definirStatus("Digite pelo menos 3 caracteres.", true);
            return;
        }

        buscaAtual?.abort();
        buscaAtual = new AbortController();
        definirStatus("Buscando...");

        try {
            resultados = REGEX_CEP.test(termo)
                ? await buscarPorCep(termo, buscaAtual.signal)
                : await buscarEndereco(termo, buscaAtual.signal);

            if (resultados.length === 0) {
                definirStatus("Nenhum local encontrado. Tente ser mais específico.", true);
            } else if (resultados.length === 1) {
                aplicarLocal(resultados[0]);
                definirStatus("");
            } else {
                definirStatus("");
                mostrarLista();
            }
        } catch (erro) {
            if (erro.name !== "AbortError") {
                definirStatus("Não foi possível buscar agora. Verifique sua conexão.", true);
            }
        }
    }

    async function buscarEndereco(termo, signal) {
        const url = `${NOMINATIM}/search?format=jsonv2&addressdetails=1&limit=5&accept-language=pt-BR&q=${encodeURIComponent(termo)}`;
        const resposta = await fetch(url, { signal, headers: { Accept: "application/json" } });
        if (!resposta.ok) throw new Error("Falha na busca");
        const dados = await resposta.json();
        return dados.map(converterNominatim);
    }

    async function buscarPorCep(termo, signal) {
        const cep = termo.replace(/\D/g, "");
        const resposta = await fetch(`https://viacep.com.br/ws/${cep}/json/`, { signal });
        if (!resposta.ok) throw new Error("Falha no ViaCEP");
        const dados = await resposta.json();
        if (dados.erro) return [];

        const local = {
            endereco: dados.logradouro || dados.localidade,
            bairro: dados.bairro || "",
            cidade: dados.localidade || "",
            estado: dados.uf || "",
            cep: dados.cep || "",
            pais: "Brasil",
            latitude: null,
            longitude: null
        };

        // Coordenadas aproximadas para o mapa (não impede salvar se falhar)
        try {
            const consulta = [dados.logradouro, dados.localidade, dados.uf, "Brasil"].filter(Boolean).join(", ");
            const [aproximado] = await buscarEndereco(consulta, signal);
            if (aproximado) {
                local.latitude = aproximado.latitude;
                local.longitude = aproximado.longitude;
            }
        } catch { /* segue sem coordenadas */ }

        return [local];
    }

    async function enderecoDoPonto(lat, lng) {
        const url = `${NOMINATIM}/reverse?format=jsonv2&addressdetails=1&accept-language=pt-BR&lat=${lat}&lon=${lng}`;
        const resposta = await fetch(url, { headers: { Accept: "application/json" } });
        if (!resposta.ok) throw new Error("Falha na busca reversa");
        const dados = await resposta.json();
        if (dados.error) throw new Error(dados.error);
        const local = converterNominatim(dados);
        local.latitude = lat;
        local.longitude = lng;
        return local;
    }

    // Converte um resultado do Nominatim para os campos do formulário
    function converterNominatim(item) {
        const a = item.address || {};
        const rua = a.road || a.pedestrian || a.footway || a.square || "";
        const primeiraParte = (item.display_name || "").split(",")[0].trim();
        const endereco = rua ? [rua, a.house_number].filter(Boolean).join(", ") : (item.name || primeiraParte);

        const iso = a["ISO3166-2-lvl4"] || "";
        const estado = a.country_code === "br" && iso.startsWith("BR-") ? iso.slice(3) : (a.state || "");
        const cep = REGEX_CEP.test(a.postcode || "") ? a.postcode : "";

        return {
            endereco,
            bairro: a.suburb || a.neighbourhood || a.quarter || a.city_district || "",
            cidade: a.city || a.town || a.village || a.municipality || "",
            estado,
            cep,
            pais: a.country || "",
            latitude: parseFloat(item.lat),
            longitude: parseFloat(item.lon),
            descricao: item.display_name || endereco
        };
    }

    // ------------------------------------------------------------------
    // Lista de resultados
    // ------------------------------------------------------------------
    function mostrarLista() {
        lista.replaceChildren(...resultados.map((local, i) => {
            const li = document.createElement("li");
            li.className = "localizacao-busca__resultado";
            li.id = `resultado-local-${i}`;
            li.setAttribute("role", "option");
            li.setAttribute("aria-selected", "false");
            li.textContent = local.endereco;
            const detalhe = document.createElement("small");
            detalhe.textContent = montarDetalhes(local) || local.descricao;
            li.append(detalhe);
            li.addEventListener("mousedown", (e) => e.preventDefault());
            li.addEventListener("click", () => escolher(i));
            return li;
        }));
        lista.hidden = false;
        input.setAttribute("aria-expanded", "true");
        indiceAtivo = -1;
    }

    function fecharLista() {
        lista.hidden = true;
        input.setAttribute("aria-expanded", "false");
        input.removeAttribute("aria-activedescendant");
        indiceAtivo = -1;
    }

    function destacar(indice) {
        const itens = lista.querySelectorAll("li");
        if (itens.length === 0) return;
        indiceAtivo = (indice + itens.length) % itens.length;
        itens.forEach((li, i) => li.setAttribute("aria-selected", String(i === indiceAtivo)));
        input.setAttribute("aria-activedescendant", itens[indiceAtivo].id);
        itens[indiceAtivo].scrollIntoView({ block: "nearest" });
    }

    function escolher(indice) {
        const local = resultados[indice];
        if (!local) return;
        fecharLista();
        aplicarLocal(local);
    }

    // ------------------------------------------------------------------
    // Aplicar o local escolhido na tela e nos campos ocultos
    // ------------------------------------------------------------------
    function montarDetalhes(local) {
        const cidadeEstado = [local.cidade, local.estado].filter(Boolean).join(", ");
        return [local.bairro, cidadeEstado, local.cep].filter(Boolean).join(" • ");
    }

    function aplicarLocal(local, { mover = true } = {}) {
        campo("endereco").value = local.endereco || "";
        campo("bairro").value = local.bairro || "";
        campo("cidade").value = local.cidade || "";
        campo("estado").value = local.estado || "";
        campo("cep").value = local.cep || "";
        campo("pais").value = local.pais || "";

        const temCoordenadas = Number.isFinite(local.latitude) && Number.isFinite(local.longitude);
        campo("latitude").value = temCoordenadas ? local.latitude.toFixed(6) : "";
        campo("longitude").value = temCoordenadas ? local.longitude.toFixed(6) : "";

        textoEndereco.textContent = local.endereco || "Local sem nome de rua";
        textoDetalhes.textContent = montarDetalhes(local) || local.pais || "";
        if (erroEndereco) erroEndereco.textContent = "";

        if (temCoordenadas && mover) moverMarcador(local.latitude, local.longitude);
        else if (temCoordenadas && pinoFallback && !mapa) pinoFallback.hidden = false;
    }

    function definirStatus(texto, erro = false) {
        status.textContent = texto;
        status.classList.toggle("localizacao-busca__status--erro", erro);
    }

    // ------------------------------------------------------------------
    // Eventos
    // ------------------------------------------------------------------
    input.addEventListener("keydown", (e) => {
        const aberta = !lista.hidden;
        if (e.key === "Enter") {
            e.preventDefault(); // não envia o formulário ao apertar Enter na busca
            if (aberta && indiceAtivo >= 0) escolher(indiceAtivo);
            else buscar();
        } else if (e.key === "ArrowDown" && aberta) {
            e.preventDefault();
            destacar(indiceAtivo + 1);
        } else if (e.key === "ArrowUp" && aberta) {
            e.preventDefault();
            destacar(indiceAtivo - 1);
        } else if (e.key === "Escape" && aberta) {
            fecharLista();
        }
    });

    input.addEventListener("blur", () => setTimeout(fecharLista, 150));
    botaoBuscar.addEventListener("click", buscar);

    form.addEventListener("submit", (e) => {
        if (!campo("endereco").value.trim()) {
            e.preventDefault();
            if (erroEndereco) erroEndereco.textContent = "Busque e selecione um local antes de salvar.";
            input.focus();
        }
    });

    iniciarMapa();
})();
