// 毎回同じ画像になるよう、乱数は種を固定する
let seed = 20261215;
function rnd() {
  seed |= 0; seed = (seed + 0x6d2b79f5) | 0;
  let t = Math.imul(seed ^ (seed >>> 15), 1 | seed);
  t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
  return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
}
const between = (a, b) => a + rnd() * (b - a);

function emit(name, w, h, draw) {
  const c = document.createElement('canvas');
  c.width = w; c.height = h;
  draw(c.getContext('2d'), w, h);
  const pre = document.createElement('pre');
  pre.id = name;
  pre.textContent = c.toDataURL('image/png');
  document.body.appendChild(pre);
}

// 札の縁を透明にして角を丸める。傾けて表示しても縁がギザギザにならない
function asCard(draw) {
  return (g, w, h) => {
    const m = 8;
    g.beginPath(); g.roundRect(m, m, w - m * 2, h - m * 2, 14); g.clip();
    g.translate(m, m); g.scale((w - m * 2) / w, (h - m * 2) / h);
    draw(g, w, h);
  };
}

function tatami(g, w, h) {
  g.fillStyle = '#b5ad72'; g.fillRect(0, 0, w, h);
  // い草：横方向の細い筋
  for (let y = 0; y < h; y += 3) {
    for (let x = -40; x < w;) {
      const len = between(60, 240);
      g.fillStyle = `hsla(${between(48, 64)},${between(24, 38)}%,${between(50, 64)}%,.75)`;
      g.fillRect(x, y, len, 2);
      x += len;
    }
    g.fillStyle = 'rgba(82,76,36,.30)'; g.fillRect(0, y + 2, w, 1);
  }
  // 縦糸の凹み
  for (let x = 0; x < w; x += 24) {
    g.fillStyle = 'rgba(70,64,30,.13)'; g.fillRect(x, 0, 2, h);
    g.fillStyle = 'rgba(255,250,210,.10)'; g.fillRect(x + 2, 0, 2, h);
  }
  // 畳縁
  for (const y of [150, 906]) {
    g.fillStyle = 'rgba(0,0,0,.25)'; g.fillRect(0, y - 3, w, 30);
    g.fillStyle = '#26382f'; g.fillRect(0, y, w, 24);
    g.strokeStyle = '#a98f4c'; g.lineWidth = 1.5;
    for (let x = 0; x < w; x += 32) {
      g.beginPath();
      g.moveTo(x, y + 12); g.lineTo(x + 8, y + 5); g.lineTo(x + 16, y + 12); g.lineTo(x + 8, y + 19);
      g.closePath(); g.stroke();
    }
  }
  const v = g.createRadialGradient(w / 2, h / 2, h * .45, w / 2, h / 2, w * .62);
  v.addColorStop(0, 'rgba(0,0,0,0)'); v.addColorStop(1, 'rgba(30,20,5,.38)');
  g.fillStyle = v; g.fillRect(0, 0, w, h);
}

function washi(g, w, h) {
  g.fillStyle = '#f2e8d0'; g.fillRect(0, 0, w, h);
  for (let i = 0; i < 2600; i++) {
    g.fillStyle = rnd() < .5 ? 'rgba(255,255,250,.35)' : 'rgba(170,145,100,.10)';
    g.fillRect(rnd() * w, rnd() * h, between(1, 5), between(1, 4));
  }
  for (let i = 0; i < 240; i++) {
    const x = rnd() * w, y = rnd() * h, a = rnd() * 6.28, l = between(12, 46);
    g.strokeStyle = rnd() < .6 ? 'rgba(255,255,255,.55)' : 'rgba(150,120,75,.22)';
    g.lineWidth = between(.5, 1.4);
    g.beginPath(); g.moveTo(x, y);
    g.quadraticCurveTo(x + Math.cos(a) * l / 2 + between(-8, 8), y + Math.sin(a) * l / 2 + between(-8, 8),
      x + Math.cos(a) * l, y + Math.sin(a) * l);
    g.stroke();
  }
}

function washiPanel(g, w, h) {
  washi(g, w, h);
  g.strokeStyle = '#4a3222'; g.lineWidth = 8; g.strokeRect(4, 4, w - 8, h - 8);
  g.strokeStyle = '#a8843f'; g.lineWidth = 2; g.strokeRect(13, 13, w - 26, h - 26);
}

function grain(g, w, h, base, dark) {
  g.fillStyle = base; g.fillRect(0, 0, w, h);
  for (let i = 0; i < h * 1.1; i++) {
    const y = rnd() * h;
    g.strokeStyle = dark + between(.05, .26).toFixed(2) + ')';
    g.lineWidth = between(.5, 2.2);
    g.beginPath(); g.moveTo(0, y);
    g.bezierCurveTo(w * .3, y + between(-7, 7), w * .6, y + between(-7, 7), w, y + between(-4, 4));
    g.stroke();
  }
}

function woodButton(g, w, h) {
  g.save();
  g.beginPath(); g.roundRect(2, 2, w - 4, h - 4, 12); g.clip();
  grain(g, w, h, '#70452a', 'rgba(38,18,8,');
  const s = g.createLinearGradient(0, 0, 0, h);
  s.addColorStop(0, 'rgba(255,225,170,.28)'); s.addColorStop(.25, 'rgba(255,225,170,0)');
  s.addColorStop(.8, 'rgba(0,0,0,0)'); s.addColorStop(1, 'rgba(0,0,0,.35)');
  g.fillStyle = s; g.fillRect(0, 0, w, h);
  g.restore();
  g.strokeStyle = '#2b170c'; g.lineWidth = 4;
  g.beginPath(); g.roundRect(3, 3, w - 6, h - 6, 11); g.stroke();
  g.strokeStyle = 'rgba(214,174,96,.75)'; g.lineWidth = 1.5;
  g.beginPath(); g.roundRect(9, 9, w - 18, h - 18, 7); g.stroke();
}

function woodPanel(g, w, h) {
  grain(g, w, h, '#4d3020', 'rgba(20,9,4,');
  g.strokeStyle = '#1f1009'; g.lineWidth = 8; g.strokeRect(4, 4, w - 8, h - 8);
  g.strokeStyle = 'rgba(190,150,85,.6)'; g.lineWidth = 2; g.strokeRect(11, 11, w - 22, h - 22);
}

function cardBack(g, w, h) {
  g.fillStyle = '#16100d'; g.fillRect(0, 0, w, h);
  g.save();
  g.beginPath(); g.rect(22, 22, w - 44, h - 44); g.clip();
  g.fillStyle = '#7d2620'; g.fillRect(0, 0, w, h);
  const r = 52;
  for (let row = 0, y = -r; y < h + r * 2; y += r / 2, row++) {   // 青海波
    for (let x = (row % 2) * r; x < w + r * 2; x += r * 2) {
      for (const [k, color] of [[1, '#7d2620'], [.72, '#8f3129'], [.42, '#7d2620']]) {
        g.beginPath(); g.arc(x, y + r, r * k, 0, 7);
        g.fillStyle = color; g.fill();
        g.strokeStyle = 'rgba(40,8,5,.55)'; g.lineWidth = 3; g.stroke();
      }
    }
  }
  g.restore();
}

function indigo(g, w, h) {
  g.fillStyle = '#1c2a48'; g.fillRect(0, 0, w, h);
  const r = 64;
  for (let row = 0, y = -r; y < h + r * 2; y += r / 2, row++) {
    for (let x = (row % 2) * r; x < w + r * 2; x += r * 2) {
      for (const k of [1, .75, .5, .25]) {
        g.beginPath(); g.arc(x, y + r, r * k, 0, 7);
        g.fillStyle = '#1c2a48'; g.fill();
        g.strokeStyle = 'rgba(170,185,215,.22)'; g.lineWidth = 2; g.stroke();
      }
    }
  }
}

function seal(g, w, h) {
  g.fillStyle = '#b3261e';
  g.beginPath(); g.roundRect(8, 8, w - 16, h - 16, 20); g.fill();
  g.strokeStyle = '#f6ead2'; g.lineWidth = 5;
  g.beginPath(); g.roundRect(18, 18, w - 36, h - 36, 13); g.stroke();
}

function softShadow(g, w, h) {
  g.shadowColor = 'rgba(0,0,0,.9)'; g.shadowBlur = 16;
  g.fillStyle = 'rgba(0,0,0,.8)'; g.fillRect(24, 24, w - 48, h - 48);
}

(async () => {
  emit('tatami', 1920, 1080, tatami);
  emit('washi_panel', 512, 512, washiPanel);
  emit('wood_button', 512, 128, woodButton);
  emit('wood_panel', 512, 512, woodPanel);
  emit('card_back', 512, 839, asCard(cardBack));
  emit('indigo', 1920, 1080, indigo);
  emit('seal', 128, 128, seal);
  emit('shadow', 128, 128, softShadow);
  for (const [name, data] of Object.entries(CARDS)) {
    const img = new Image();
    img.src = 'data:image/svg+xml;base64,' + data;
    await img.decode();
    emit(name, 512, 839, asCard((g, w, h) => g.drawImage(img, 0, 0, w, h)));
  }
})();
