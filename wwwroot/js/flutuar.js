(function () {
  if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;

  const itens = [];

  function registrar(raiz) {
    (raiz || document).querySelectorAll('[data-flutuar], .flutua').forEach(function (el) {
      if (el.dataset.flutuarOk) return;
      el.dataset.flutuarOk = '1';
      itens.push({
        el: el,
        // profundidade: positivo = mais perto, negativo = mais longe
        z: parseFloat(el.dataset.z) || (Math.random() * 80 - 20),
        // intensidade do balanço vertical
        amp: parseFloat(el.dataset.amp) || (4 + Math.random() * 6),
        vel: 0.4 + Math.random() * 0.5,
        fase: Math.random() * Math.PI * 2
      });
    });
  }
  registrar();

  // se você carregar conteúdo dinamicamente, chame: window.registrarFlutuantes(novoContainer)
  window.registrarFlutuantes = registrar;

  // mouse suavizado
  let alvoX = 0, alvoY = 0, mx = 0, my = 0;
  window.addEventListener('mousemove', function (e) {
    alvoX = (e.clientX / window.innerWidth - 0.5) * 2;
    alvoY = (e.clientY / window.innerHeight - 0.5) * 2;
  });

  let rodando = true;
  document.addEventListener('visibilitychange', function () {
    rodando = !document.hidden;
    if (rodando) requestAnimationFrame(animar);
  });

  function animar(agora) {
    if (!rodando) return;
    const t = agora / 1000;

    mx += (alvoX - mx) * 0.06;
    my += (alvoY - my) * 0.06;

    itens.forEach(function (it) {
      // perto se move mais com o mouse, longe menos
      const k = it.z * 0.12;
      const x = -mx * k;
      const y = -my * k + Math.sin(t * it.vel + it.fase) * it.amp;

      it.el.style.translate = x.toFixed(2) + 'px ' + y.toFixed(2) + 'px ' + it.z + 'px';
      it.el.style.rotate = '0 1 0 ' + (mx * 3).toFixed(2) + 'deg'; // leve giro no eixo Y
    });

    requestAnimationFrame(animar);
  }
  requestAnimationFrame(animar);
})();