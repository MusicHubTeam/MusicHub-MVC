
(function () {
  // as ondas só ligam nas páginas que usam ViewData["OndasAtivas"] = true
  if (document.getElementById('ondas')?.dataset.ativo !== 'sim') return;

  const CONFIG = {
    lineColor: '#380b1d',
    accentColor: '#611231',
    spacing: 10,        // espaço entre as linhas (px)
    lineWidth: 1,
    amplitude: 32,      // quanto as linhas balançam (px)
    twist: 1,
    speed: 1,           // 0 deixa parado
    mouseRadius: 175,
    mouseStrength: 1,
    bounce: 0.5,
    returnDuration: 1.4
  };

  const container = document.getElementById('ondas');
  if (!container) return;

  const canvas = document.createElement('canvas');
  container.appendChild(canvas);

  const gl = canvas.getContext('webgl2', {
    alpha: true, premultipliedAlpha: true, antialias: false, depth: false, stencil: false
  });
  if (!gl) return;

  const CELL = 12;
  const STEP = 4;
  const INTRO_SECONDS = 2.2;
  const RIPPLE_SPEED = 640;
  const RIPPLE_WIDTH = 64;
  const RIPPLE_IMPULSE = (RIPPLE_WIDTH * Math.sqrt(Math.PI / 2)) / RIPPLE_SPEED;
  const MAX_VERTICES = 1600000;

  const VERTEX = `#version 300 es
precision highp float;
precision highp int;
uniform vec2 uView;
uniform float uRatio;
uniform float uSpacing;
uniform float uStep;
uniform vec2 uStart;
uniform float uAmplitude;
uniform vec2 uDrift;
uniform float uTwist;
uniform sampler2D uField;
uniform ivec2 uFieldSize;
uniform float uCell;
uniform float uLimit;
uniform float uReach;
uniform float uReveal;
uniform float uBand;
out float vAcross;
out float vEnergy;
out float vShow;

const vec2 GRADIENTS[12] = vec2[12](
  vec2(1.0, 1.0), vec2(-1.0, 1.0), vec2(1.0, -1.0), vec2(-1.0, -1.0),
  vec2(1.0, 0.0), vec2(-1.0, 0.0), vec2(1.0, 0.0), vec2(-1.0, 0.0),
  vec2(0.0, 1.0), vec2(0.0, -1.0), vec2(0.0, 1.0), vec2(0.0, -1.0)
);

vec2 gradient(vec2 cell) {
  uvec2 q = uvec2(ivec2(cell) + 65536);
  q = 1103515245u * ((q >> 1u) ^ q.yx);
  uint n = 1103515245u * (q.x ^ (q.y >> 3u));
  return GRADIENTS[(n >> 16u) % 12u];
}

float ease(float t) {
  return t * t * t * (t * (t * 6.0 - 15.0) + 10.0);
}

float perlin(vec2 p) {
  vec2 i = floor(p);
  vec2 f = p - i;
  float n00 = dot(gradient(i), f);
  float n10 = dot(gradient(i + vec2(1.0, 0.0)), f - vec2(1.0, 0.0));
  float n01 = dot(gradient(i + vec2(0.0, 1.0)), f - vec2(0.0, 1.0));
  float n11 = dot(gradient(i + vec2(1.0, 1.0)), f - vec2(1.0, 1.0));
  vec2 u = vec2(ease(f.x), ease(f.y));
  return mix(mix(n00, n10, u.x), mix(n01, n11, u.x), u.y);
}

vec2 node(ivec2 cell) {
  return texelFetch(uField, clamp(cell, ivec2(0), uFieldSize - 1), 0).xy;
}

void weights(float f, out vec4 w, out vec4 d) {
  float g = 1.0 - f;
  float f2 = f * f;
  float f3 = f2 * f;
  w = vec4(g * g * g, 3.0 * f3 - 6.0 * f2 + 4.0, -3.0 * f3 + 3.0 * f2 + 3.0 * f + 1.0, f3) / 6.0;
  d = vec4(-g * g, 3.0 * f2 - 4.0 * f, -3.0 * f2 + 2.0 * f + 1.0, f2) * 0.5;
}

vec2 field(vec2 point, out mat2 slope) {
  vec2 t = point / uCell;
  vec2 base = floor(t);
  vec2 f = t - base;
  vec4 wx;
  vec4 dx;
  vec4 wy;
  vec4 dy;
  weights(f.x, wx, dx);
  weights(f.y, wy, dy);
  ivec2 origin = ivec2(base) - 1;
  vec2 value = vec2(0.0);
  vec2 alongX = vec2(0.0);
  vec2 alongY = vec2(0.0);
  for (int j = 0; j < 4; j++) {
    vec2 row = vec2(0.0);
    vec2 rowSlope = vec2(0.0);
    for (int i = 0; i < 4; i++) {
      vec2 tap = node(origin + ivec2(i, j));
      row += tap * wx[i];
      rowSlope += tap * dx[i];
    }
    value += row * wy[j];
    alongX += rowSlope * wy[j];
    alongY += row * dy[j];
  }
  float size = length(value);
  float scale = size > 0.0001 ? uLimit * tanh(size / uLimit) / size : 1.0;
  slope = mat2(alongX, alongY) * (scale / uCell);
  return value * scale;
}

vec2 wave(vec2 rest) {
  float turn = perlin(rest * vec2(0.002, 0.0015) + uDrift) * 12.0 * uTwist;
  return uView * 0.5 + rest + vec2(cos(turn), sin(turn) * 0.5) * uAmplitude;
}

void main() {
  int index = gl_VertexID >> 1;
  float side = float(gl_VertexID & 1) * 2.0 - 1.0;
  float u = uStart.x + float(gl_InstanceID) * uSpacing;
  float v = uStart.y + float(index) * uStep;
  vec2 flowing = wave(vec2(u, v));
  vec2 bend = wave(vec2(u, v + uStep)) - wave(vec2(u, v - uStep));
  mat2 slope;
  vec2 shift = field(flowing, slope);
  vec2 point = flowing + shift;
  vec2 tangent = bend + slope * bend;
  float span = max(length(tangent), 0.0001);
  vec2 normal = vec2(-tangent.y, tangent.x) / span;
  vec2 corner = point + normal * side * uReach / uRatio;
  vAcross = side * uReach;
  vEnergy = length(shift);
  vShow = clamp((uReveal - abs(u)) / uBand, 0.0, 1.0);
  vec2 clip = corner / uView * 2.0 - 1.0;
  gl_Position = vec4(clip.x, -clip.y, 0.0, 1.0);
}`;

  const FRAGMENT = `#version 300 es
precision highp float;
uniform float uHalf;
uniform float uThin;
uniform vec3 uColor;
uniform vec3 uAccent;
uniform float uHeat;
in float vAcross;
in float vEnergy;
in float vShow;
out vec4 outColor;

void main() {
  float coverage = clamp(uHalf + 0.5 - abs(vAcross), 0.0, 1.0) * uThin;
  float heat = smoothstep(0.0, uHeat, vEnergy);
  float alpha = coverage * mix(0.62, 1.0, heat) * vShow;
  outColor = vec4(mix(uColor, uAccent, heat) * alpha, alpha);
}`;

  const clamp = (value, min, max) => Math.min(max, Math.max(min, value));

  const smootherstep = value => {
    const t = clamp(value, 0, 1);
    return t * t * t * (t * (t * 6 - 15) + 10);
  };

  function compile(type, source) {
    const shader = gl.createShader(type);
    gl.shaderSource(shader, source);
    gl.compileShader(shader);
    if (!gl.getShaderParameter(shader, gl.COMPILE_STATUS)) {
      console.error('ondas.js:', gl.getShaderInfoLog(shader));
    }
    return shader;
  }

  const program = gl.createProgram();
  gl.attachShader(program, compile(gl.VERTEX_SHADER, VERTEX));
  gl.attachShader(program, compile(gl.FRAGMENT_SHADER, FRAGMENT));
  gl.linkProgram(program);
  if (!gl.getProgramParameter(program, gl.LINK_STATUS)) {
    console.error('ondas.js:', gl.getProgramInfoLog(program));
    return;
  }

  const u = {};
  const total = gl.getProgramParameter(program, gl.ACTIVE_UNIFORMS);
  for (let i = 0; i < total; i++) {
    const info = gl.getActiveUniform(program, i);
    u[info.name] = gl.getUniformLocation(program, info.name);
  }

  const vao = gl.createVertexArray();
  const texture = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, texture);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.NEAREST);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER, gl.NEAREST);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);

  const hexParaRgb = hex => [1, 3, 5].map(i => parseInt(hex.slice(i, i + 2), 16) / 255);
  const cor = hexParaRgb(CONFIG.lineColor);
  const destaque = hexParaRgb(CONFIG.accentColor);

  const reduce = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  const view = { width: 1, height: 1, ratio: 1 };
  const grid = { cols: 0, rows: 0, shift: null, speed: null, top: 0, bottom: -1, left: 0, right: -1 };
  const pointer = { x: 0, y: 0, sx: 0, sy: 0, vx: 0, vy: 0, inside: false };
  const ripples = [];
  const state = { flow: 0, intro: reduce ? 1 : 0 };
  const limit = Math.max(12, CONFIG.mouseRadius * 0.5);
  let raf = 0;
  let last = 0;

  function rebuild() {
    grid.cols = Math.ceil(view.width / CELL) + 2;
    grid.rows = Math.ceil(view.height / CELL) + 2;
    grid.shift = new Float32Array(grid.cols * grid.rows * 2);
    grid.speed = new Float32Array(grid.cols * grid.rows * 2);
    grid.top = 0;
    grid.bottom = -1;
    gl.bindTexture(gl.TEXTURE_2D, texture);
    gl.texImage2D(gl.TEXTURE_2D, 0, gl.RG32F, grid.cols, grid.rows, 0, gl.RG, gl.FLOAT, grid.shift);
  }

  // Marca a área da grade que precisa ser simulada
  function include(x0, y0, x1, y1) {
    const c0 = clamp(Math.floor(x0 / CELL), 0, grid.cols - 1);
    const c1 = clamp(Math.ceil(x1 / CELL), 0, grid.cols - 1);
    const r0 = clamp(Math.floor(y0 / CELL), 0, grid.rows - 1);
    const r1 = clamp(Math.ceil(y1 / CELL), 0, grid.rows - 1);
    const empty = grid.bottom < grid.top;
    grid.top = empty ? r0 : Math.min(grid.top, r0);
    grid.bottom = empty ? r1 : Math.max(grid.bottom, r1);
    grid.left = empty ? c0 : Math.min(grid.left, c0);
    grid.right = empty ? c1 : Math.max(grid.right, c1);
  }

  // Física das linhas: mouse arrasta, clique gera uma ondulação
  function simulate(dt) {
    const follow = 1 - Math.exp(-dt / 0.045);
    const nx = pointer.sx + (pointer.x - pointer.sx) * follow;
    const ny = pointer.sy + (pointer.y - pointer.sy) * follow;
    const blend = 1 - Math.exp(-dt / 0.06);
    pointer.vx += ((nx - pointer.sx) / dt - pointer.vx) * blend;
    pointer.vy += ((ny - pointer.sy) / dt - pointer.vy) * blend;
    pointer.sx = nx;
    pointer.sy = ny;

    const zeta = 1 - 0.85 * CONFIG.bounce;
    const omega = 4 / (zeta * CONFIG.returnDuration);
    const radius = CONFIG.mouseRadius;
    const speedNow = Math.hypot(pointer.vx, pointer.vy);
    const drive = pointer.inside && !reduce ? 26000 * Math.tanh(speedNow / 1400) * CONFIG.mouseStrength : 0;
    if (drive > 1) include(pointer.sx - radius, pointer.sy - radius, pointer.sx + radius, pointer.sy + radius);

    const live = [];
    for (let i = ripples.length - 1; i >= 0; i--) {
      const ripple = ripples[i];
      ripple.age += dt;
      const front = ripple.age * RIPPLE_SPEED;
      const life = 1 - front / ripple.range;
      if (life <= 0) {
        ripples.splice(i, 1);
        continue;
      }
      const reach = front + RIPPLE_WIDTH * 3;
      include(ripple.x - reach, ripple.y - reach, ripple.x + reach, ripple.y + reach);
      live.push({ x: ripple.x, y: ripple.y, front, power: (150 * omega * life * Math.sqrt(life)) / RIPPLE_IMPULSE });
    }

    if (grid.bottom < grid.top) return;

    const stiffness = omega * omega;
    const damping = 2 * zeta * omega;
    const steps = Math.min(16, Math.max(1, Math.ceil(dt / Math.min(1 / 120, 0.6 / omega))));
    const h = dt / steps;
    const dirX = speedNow > 0.001 ? pointer.vx / speedNow : 0;
    const dirY = speedNow > 0.001 ? pointer.vy / speedNow : 0;
    const { cols, shift, speed: velocity, left, right } = grid;
    let peak = 0;

    for (let row = grid.top; row <= grid.bottom; row++) {
      const y = row * CELL;
      for (let col = left; col <= right; col++) {
        const x = col * CELL;
        const index = (row * cols + col) * 2;
        let ax = 0;
        let ay = 0;
        if (drive > 1) {
          const distance = Math.hypot(x - pointer.sx, y - pointer.sy);
          if (distance < radius) {
            const weight = smootherstep(1 - distance / radius) * drive;
            ax += dirX * weight;
            ay += dirY * weight;
          }
        }
        for (const ripple of live) {
          const ex = x - ripple.x;
          const ey = y - ripple.y;
          const distance = Math.hypot(ex, ey);
          const offset = (distance - ripple.front) / RIPPLE_WIDTH;
          if (distance > 0.001 && Math.abs(offset) < 3) {
            const push = ripple.power * Math.exp(-offset * offset * 2) * smootherstep(distance / 56);
            ax += (ex / distance) * push;
            ay += (ey / distance) * push;
          }
        }
        let px = shift[index];
        let py = shift[index + 1];
        let vx = velocity[index];
        let vy = velocity[index + 1];
        for (let k = 0; k < steps; k++) {
          vx += (ax - stiffness * px - damping * vx) * h;
          vy += (ay - stiffness * py - damping * vy) * h;
          px += vx * h;
          py += vy * h;
        }
        shift[index] = px;
        shift[index + 1] = py;
        velocity[index] = vx;
        velocity[index + 1] = vy;
        peak = Math.max(peak, Math.abs(px) + Math.abs(py) + (Math.abs(vx) + Math.abs(vy)) * 0.05);
      }
    }

    const top = grid.top;
    const height = grid.bottom - grid.top + 1;
    if (peak < 0.02 && drive <= 1 && !live.length) {
      for (let row = grid.top; row <= grid.bottom; row++) {
        shift.fill(0, (row * cols + left) * 2, (row * cols + right + 1) * 2);
        velocity.fill(0, (row * cols + left) * 2, (row * cols + right + 1) * 2);
      }
      grid.top = 0;
      grid.bottom = -1;
    }
    gl.bindTexture(gl.TEXTURE_2D, texture);
    gl.texSubImage2D(gl.TEXTURE_2D, 0, 0, top, cols, height, gl.RG, gl.FLOAT,
      shift.subarray(top * cols * 2, (top + height) * cols * 2));
  }

  function render() {
    const margin = CONFIG.amplitude * 1.1 + limit + CONFIG.spacing * 2 + 8;
    const reachU = view.width / 2 + margin;
    const reachV = view.height / 2 + margin;
    const half = Math.ceil(reachU / CONFIG.spacing);
    const lines = half * 2 + 1;
    let step = STEP;
    let samples = Math.ceil((reachV * 2) / step) + 1;
    if (lines * samples * 2 > MAX_VERTICES) {
      samples = Math.max(16, Math.floor(MAX_VERTICES / (lines * 2)));
      step = (reachV * 2) / (samples - 1);
    }
    const width = CONFIG.lineWidth * view.ratio;
    const halfWidth = Math.max(0.5, width / 2);
    const reveal = reduce ? 1e6 : (1 - Math.pow(1 - clamp(state.intro / 0.7, 0, 1), 3)) * reachU * 1.3;
    const swell = reduce ? 1 : smootherstep((state.intro - 0.1) / 0.9);

    gl.viewport(0, 0, canvas.width, canvas.height);
    gl.clearColor(0, 0, 0, 0);
    gl.clear(gl.COLOR_BUFFER_BIT);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.useProgram(program);
    gl.bindVertexArray(vao);
    gl.activeTexture(gl.TEXTURE0);
    gl.bindTexture(gl.TEXTURE_2D, texture);
    gl.uniform1i(u.uField, 0);
    gl.uniform2f(u.uView, view.width, view.height);
    gl.uniform1f(u.uRatio, view.ratio);
    gl.uniform1f(u.uSpacing, CONFIG.spacing);
    gl.uniform1f(u.uStep, step);
    gl.uniform2f(u.uStart, -half * CONFIG.spacing, -reachV);
    gl.uniform1f(u.uAmplitude, CONFIG.amplitude * swell);
    gl.uniform2f(u.uDrift, state.flow * 0.025, state.flow * 0.0075);
    gl.uniform1f(u.uTwist, CONFIG.twist);
    gl.uniform2i(u.uFieldSize, grid.cols, grid.rows);
    gl.uniform1f(u.uCell, CELL);
    gl.uniform1f(u.uLimit, limit);
    gl.uniform1f(u.uReach, halfWidth + 1);
    gl.uniform1f(u.uReveal, reveal);
    gl.uniform1f(u.uBand, Math.max(1, reachU * 0.3));
    gl.uniform1f(u.uHalf, halfWidth);
    gl.uniform1f(u.uThin, Math.min(1, width));
    gl.uniform3fv(u.uColor, cor);
    gl.uniform3fv(u.uAccent, destaque);
    gl.uniform1f(u.uHeat, limit * 0.55);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, samples * 2, lines);
  }

  function frame(now) {
    const dt = last ? clamp((now - last) / 1000, 0.0005, 0.05) : 1 / 60;
    last = now;
    state.flow += dt * CONFIG.speed;
    state.intro = Math.min(1, state.intro + dt / INTRO_SECONDS);
    simulate(dt);
    render();
    raf = requestAnimationFrame(frame);
  }

  function resize() {
    const ratio = Math.min(window.devicePixelRatio || 1, 2);
    view.width = Math.max(1, container.clientWidth);
    view.height = Math.max(1, container.clientHeight);
    canvas.width = Math.round(view.width * ratio);
    canvas.height = Math.round(view.height * ratio);
    view.ratio = canvas.width / view.width;
    rebuild();
    render();
  }

  function place(event) {
    const rect = container.getBoundingClientRect();
    const x = event.clientX - rect.left;
    const y = event.clientY - rect.top;
    if (!pointer.inside) {
      pointer.sx = x;
      pointer.sy = y;
      pointer.vx = 0;
      pointer.vy = 0;
    }
    pointer.inside = true;
    pointer.x = x;
    pointer.y = y;
  }

  window.addEventListener('resize', resize);
  resize();

  // Com animações desligadas no sistema, fica só o primeiro quadro
  if (reduce) return;

  window.addEventListener('pointermove', place, { passive: true });
  window.addEventListener('pointerdown', event => {
    place(event);
    ripples.push({
      x: pointer.x,
      y: pointer.y,
      age: 0,
      range: Math.max(360, Math.hypot(view.width, view.height) * 0.55)
    });
    if (ripples.length > 6) ripples.shift();
  }, { passive: true });
  document.documentElement.addEventListener('pointerleave', () => { pointer.inside = false; });
  document.addEventListener('visibilitychange', () => {
    cancelAnimationFrame(raf);
    last = 0;
    if (!document.hidden) raf = requestAnimationFrame(frame);
  });

  raf = requestAnimationFrame(frame);
})();
