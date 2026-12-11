// =====================================================================
// dibujar_puerta_fuego.js
// Proyecto: Inti y Killa
// Descripción: Dibuja PuertaFuego.png (dibujo propio, pareja de PuertaAgua):
//              arco de piedra cálida, dos soles, una llama y madera naranja.
//              Después hay que correr separar_puertas.js para sacar la hoja.
// Uso: node dibujar_puerta_fuego.js <carpeta temporal>  (Edge y ffmpeg)
// =====================================================================
const fs = require('fs');
const path = require('path');
const { execFileSync } = require('child_process');
const temporal = process.argv[2];
const C = '#1f1433';
const T = `stroke="${C}" stroke-width="9" stroke-linejoin="round" stroke-linecap="round"`;
const F = `stroke="${C}" stroke-width="6" stroke-linejoin="round" stroke-linecap="round"`;

// Punto sobre una elipse centrada en el arco (grados: 0 = derecha, 90 = arriba).
const cx = 267, cy = 300;
const en = (rx, ry, g) => `${(cx + rx * Math.cos(g * Math.PI / 180)).toFixed(1)} ${(cy - ry * Math.sin(g * Math.PI / 180)).toFixed(1)}`;
const dovela = (g1, g2, color) => `<path d="M${en(124, 160, g1)} A124 160 0 0 0 ${en(124, 160, g2)} L${en(180, 278, g2)} A180 278 0 0 1 ${en(180, 278, g1)} Z" fill="${color}" ${F}/>`;

function sol(x, y) {
  let r = '';
  for (let i = 0; i < 10; i++) r += `<path d="M${x - 8} ${y - 24} L${x} ${y - 40} L${x + 8} ${y - 24} Z" transform="rotate(${i * 36} ${x} ${y})" fill="#ffb52e" ${F.replace('6', '4')}/>`;
  return r + `<circle cx="${x}" cy="${y}" r="24" fill="#ffd45c" ${F}/><path d="M${x - 13} ${y - 6} A14 14 0 0 1 ${x + 3} ${y - 14}" fill="none" stroke="#fff4c2" stroke-width="6" stroke-linecap="round"/>`;
}

const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="458" height="674" style="position:absolute;left:0;top:0">
<defs><linearGradient id="m" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#e2542c"/><stop offset=".45" stop-color="#ff8a35"/><stop offset="1" stop-color="#e65a2a"/></linearGradient>
<clipPath id="h"><path d="M151 646 V300 A115.5 153 0 0 1 382 300 V646 Z"/></clipPath></defs>
<path d="M14 572 L24 560 V300 Q30 60 206 14 L268 18 L268 660 L90 662 L14 634 Z" fill="#7d6468" ${T}/>
<path d="M26 330 L88 336 M26 468 L88 476 M46 206 L112 226 M96 92 L150 142" fill="none" ${F}/>
<path d="M87 572 V300 A180 278 0 0 1 447 300 V572 Z" fill="#cdb49f" ${T}/>
${dovela(0, 33, '#d3bba5')}${dovela(33, 66, '#dcc6b0')}${dovela(66, 114, '#ead7c0')}${dovela(114, 147, '#dcc6b0')}${dovela(147, 180, '#d3bba5')}
<path d="M87 300 H143 V420 H87 Z M87 420 H143 V572 H87 Z M391 300 H447 V440 H391 Z M391 440 H447 V572 H391 Z" fill="#d8c1ab" ${F}/>
<path d="M97 310 V410 M97 430 V560 M401 310 V430 M401 450 V560" stroke="#f1e2cf" stroke-width="7" stroke-linecap="round"/>
<g fill="#b59a88"><ellipse cx="118" cy="380" rx="9" ry="12"/><circle cx="126" cy="352" r="4"/><ellipse cx="112" cy="520" rx="8" ry="10"/><circle cx="128" cy="494" r="4"/><ellipse cx="424" cy="392" rx="8" ry="11"/><circle cx="432" cy="364" r="4"/><ellipse cx="426" cy="524" rx="8" ry="10"/><circle cx="190" cy="92" r="6"/><circle cx="350" cy="86" r="6"/><circle cx="334" cy="106" r="4"/></g>
<path d="M120 644 H420 V662 H120 Z" fill="#8f7568" ${T}/>
<path d="M14 572 L90 578 L90 664 L14 636 Z" fill="#6d5559" ${T}/><path d="M84 570 H151 V664 H84 Z" fill="#e0cab4" ${T}/><path d="M382 570 H452 V656 H382 Z" fill="#e0cab4" ${T}/><path d="M96 584 H138 M394 584 H440" stroke="#f6e9d8" stroke-width="7" stroke-linecap="round"/>
<path d="M151 646 V300 A115.5 153 0 0 1 382 300 V646 Z" fill="url(#m)" ${T}/>
<g clip-path="url(#h)"><path d="M151 300 A115.5 153 0 0 1 382 300 V330 A115.5 140 0 0 0 151 330 Z" fill="#b93a22" opacity=".75"/>
<g fill="none" stroke="#a8341f" stroke-width="6"><path d="M206 120 V660 M266 120 V660 M326 120 V660"/></g>
<g fill="none" stroke="#ffc266" stroke-width="5" stroke-linecap="round"><path d="M214 250 V420 M274 230 V380 M334 280 V400 M160 340 V470 M274 520 V610 M214 560 V630"/></g>
<g fill="none" stroke="#c7482a" stroke-width="4" stroke-linecap="round"><path d="M236 330 q-14 34 0 70 q14 -36 0 -70 Z M178 530 q-12 28 0 58 q12 -30 0 -58 Z M298 470 q-13 30 0 62 q13 -32 0 -62 Z"/></g></g>
<circle cx="350" cy="430" r="23" fill="#8c5a1e" ${F}/><circle cx="354" cy="426" r="14" fill="#ffd45c" ${F.replace('6', '4')}/><circle cx="350" cy="421" r="4" fill="#fff4c2"/>
<path d="M267 40 Q274 62 292 76 Q304 92 296 112 Q288 132 267 132 Q246 132 238 112 Q232 94 246 80 Q248 92 256 92 Q254 62 267 40 Z" fill="#ff6a2b" ${F}/><path d="M268 84 Q284 100 280 114 Q276 124 267 124 Q256 122 255 112 Q256 100 268 84 Z" fill="#ffd45c"/>
${sol(114, 222)}${sol(416, 222)}</svg>`;

const pagina = path.join(temporal, 'puerta.html'), foto = path.join(temporal, 'puerta.png');
fs.rmSync(foto, { force: true });
fs.writeFileSync(pagina, `<html><body style="margin:0;background:transparent">${svg}</body></html>`);
execFileSync('C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', ['--headless', '--disable-gpu', '--hide-scrollbars', '--force-device-scale-factor=1', '--default-background-color=00000000', '--user-data-dir=' + path.join(temporal, 'perfil_edge_' + process.pid), '--window-size=800,800', '--screenshot=' + foto, 'file:///' + pagina.replace(/\\/g, '/')], { stdio: 'ignore' });
// Edge a veces termina antes de guardar la foto: se la espera unos segundos.
for (let i = 0; i < 40 && fs.existsSync(foto) === false; i++) Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, 500);
execFileSync('ffmpeg', ['-v', 'error', '-y', '-i', foto, '-vf', 'crop=458:674:0:0', '-pix_fmt', 'rgba', path.join(__dirname, '..', 'Assets', '_Proyecto', '03_Sprites', 'Niveles', 'PuertaFuego.png')]);
