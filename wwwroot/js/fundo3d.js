(function () {
  const canvas = document.getElementById('bg3d');
  if (!canvas || !window.THREE) return;

  const reduzirMovimento = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  // ===== Básico: renderer, cena, câmera =====
  const renderer = new THREE.WebGLRenderer({ canvas, alpha: true, antialias: true });
  renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));

  const scene = new THREE.Scene();
  scene.fog = new THREE.FogExp2(0x0b1020, 0.035); // longe = some no escuro (dá profundidade)

  const camera = new THREE.PerspectiveCamera(60, 1, 0.1, 200);
  camera.position.z = 8;

  // ===== Textura redonda para as partículas =====
  function texturaCirculo() {
    const c = document.createElement('canvas');
    c.width = c.height = 64;
    const ctx = c.getContext('2d');
    const g = ctx.createRadialGradient(32, 32, 0, 32, 32, 32);
    g.addColorStop(0, 'rgba(255,255,255,1)');
    g.addColorStop(0.4, 'rgba(255,255,255,0.4)');
    g.addColorStop(1, 'rgba(255,255,255,0)');
    ctx.fillStyle = g;
    ctx.fillRect(0, 0, 64, 64);
    return new THREE.CanvasTexture(c);
  }
  const circulo = texturaCirculo();

  // ===== Partículas em camadas de profundidade =====
  function criarParticulas(qtd, tamanho, cor, espalhamento) {
    const geo = new THREE.BufferGeometry();
    const pos = new Float32Array(qtd * 3);
    for (let i = 0; i < pos.length; i++) {
      pos[i] = (Math.random() - 0.5) * espalhamento;
    }
    geo.setAttribute('position', new THREE.BufferAttribute(pos, 3));

    const mat = new THREE.PointsMaterial({
      size: tamanho,
      color: cor,
      map: circulo,
      transparent: true,
      opacity: 0.9,
      depthWrite: false,
      blending: THREE.AdditiveBlending
    });

    const pontos = new THREE.Points(geo, mat);
    scene.add(pontos);
    return pontos;
  }

  const longe = criarParticulas(900, 0.08, 0x6677ff, 50);
  const meio = criarParticulas(400, 0.14, 0xc86bff, 30);
  const perto = criarParticulas(120, 0.25, 0x4de0c0, 16);

  const formas = [];
  const geometrias = [
    new THREE.IcosahedronGeometry(1, 0),
    new THREE.OctahedronGeometry(1, 0)
  ];
  const cores = [0x6677ff, 0xc86bff, 0x4de0c0];

  // Nas páginas com ondas ficam só as partículas, sem as formas
  const qtdFormas = document.getElementById('ondas') ? 0 : 9;

  for (let i = 0; i < qtdFormas; i++) {
    const mat = new THREE.MeshBasicMaterial({
      color: cores[i % cores.length],
      wireframe: true,
      transparent: true,
      opacity: 0.35
    });
    const malha = new THREE.Mesh(geometrias[i % geometrias.length], mat);
    malha.position.set(
      (Math.random() - 0.5) * 22,
      (Math.random() - 0.5) * 14,
      -Math.random() * 18
    );
    const escala = 0.5 + Math.random() * 1.2;
    malha.scale.setScalar(escala);
    malha.userData = {
      girox: (Math.random() - 0.5) * 0.004,
      giroy: (Math.random() - 0.5) * 0.004,
      yBase: malha.position.y,
      fase: Math.random() * Math.PI * 2
    };
    scene.add(malha);
    formas.push(malha);
  }

  const camadasCor = [
    { alvo: longe.material.color, dh: 0.00, ds: -0.10, dl: -0.05 },
    { alvo: meio.material.color, dh: 0.04, ds: 0.00, dl: 0.05 },
    { alvo: perto.material.color, dh: -0.04, ds: 0.05, dl: 0.15 }
  ];
  formas.forEach(function (f, i) {
    const v = [0.00, 0.04, -0.04][i % 3];
    camadasCor.push({ alvo: f.material.color, dh: v, ds: 0, dl: 0.05 });
  });

  const corBase = new THREE.Color(0x6677ff);
  const corAtual = corBase.clone();
  const corDestino = corBase.clone();
  const hsl = { h: 0, s: 0, l: 0 };
  const tmp = new THREE.Color();

  function aplicarCores(cor) {
    cor.getHSL(hsl);
    camadasCor.forEach(function (c) {
      const h = (hsl.h + c.dh + 1) % 1;
      const s = Math.min(1, Math.max(0, hsl.s + c.ds));
      const l = Math.min(0.85, Math.max(0.35, hsl.l + c.dl));
      tmp.setHSL(h, s, l);
      c.alvo.copy(tmp);
    });
  }
  aplicarCores(corAtual);

  function lerAccent() {
    const valor = getComputedStyle(document.documentElement)
      .getPropertyValue('--accent').trim();
    if (valor) corDestino.set(valor);

  }
  lerAccent();
  window.addEventListener('cor-accent-mudou', lerAccent);

  let alvoX = 0, alvoY = 0;

  window.addEventListener('mousemove', function (e) {
    alvoX = (e.clientX / window.innerWidth - 0.5) * 2;
    alvoY = (e.clientY / window.innerHeight - 0.5) * 2;
  });

  window.addEventListener('deviceorientation', function (e) {
    if (e.gamma === null) return;
    alvoX = Math.max(-1, Math.min(1, e.gamma / 30));
    alvoY = Math.max(-1, Math.min(1, (e.beta - 45) / 30));
  });

  function ajustar() {
    const w = window.innerWidth, h = window.innerHeight;
    renderer.setSize(w, h, false);
    camera.aspect = w / h;
    camera.updateProjectionMatrix();
  }
  window.addEventListener('resize', ajustar);
  ajustar();

  const relogio = new THREE.Clock();
  let rodando = true;

  function animar() {
    if (!rodando) return;
    requestAnimationFrame(animar);

    const t = relogio.getElapsedTime();

    corAtual.lerp(corDestino, 0.04);
    aplicarCores(corAtual);







    camera.position.x += (alvoX * 1.5 - camera.position.x) * 0.04;
    camera.position.y += (-alvoY * 1.0 - camera.position.y) * 0.04;
    camera.lookAt(0, 0, 0);

    longe.rotation.y = t * 0.01;
    meio.rotation.y = t * 0.02;
    perto.rotation.y = t * 0.035;

    formas.forEach(function (f) {
      f.rotation.x += f.userData.girox;
      f.rotation.y += f.userData.giroy;
      f.position.y = f.userData.yBase + Math.sin(t * 0.5 + f.userData.fase) * 0.4;
    });

    renderer.render(scene, camera);
  }

  if (reduzirMovimento) {
    renderer.render(scene, camera);
  } else {
    animar();
  }

  document.addEventListener('visibilitychange', function () {
    if (reduzirMovimento) return;
    if (document.hidden) {
      rodando = false;
    } else if (!rodando) {
      rodando = true;
      animar();
    }
  });
})();