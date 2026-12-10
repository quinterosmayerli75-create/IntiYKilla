// =====================================================================
// dibujar_enemigos.js
// Proyecto: Inti y Killa
// Descripción: Dibuja los enemigos como SVG y los guarda como PNG con fondo
//              transparente en Assets/_Proyecto/03_Sprites/Enemigos. Cada uno
//              tiene una o dos posturas (_1 y _2) que el juego alterna.
//              Todos miran a la derecha.
// Uso: node dibujar_enemigos.js   (necesita Microsoft Edge y ffmpeg)
// =====================================================================
const fs = require('fs');
const path = require('path');
const { execFileSync } = require('child_process');

const salida = path.join(__dirname, '..', 'Assets', '_Proyecto', '03_Sprites', 'Enemigos');
const C = '#2b1438'; // contorno, el mismo tono que Inti y Killa
const T = `stroke="${C}" stroke-width="8" stroke-linejoin="round" stroke-linecap="round"`;
const F = `stroke="${C}" stroke-width="5" stroke-linejoin="round" stroke-linecap="round"`;
const espejo = (ancho, s) => s + `<g transform="translate(${ancho},0) scale(-1,1)">${s}</g>`;

function murcielago(p) {
  const ala = p === 1
    ? 'M104 122 C76 88 44 58 12 46 C18 76 14 100 24 130 C36 116 50 120 58 140 C68 128 82 134 94 160 Z'
    : 'M104 118 C70 102 36 108 10 138 C22 154 22 176 18 206 C34 188 48 186 60 198 C66 180 82 172 100 172 Z';
  const nervio = p === 1 ? 'M98 128 C72 104 48 92 24 88' : 'M98 128 C70 124 46 134 26 152';
  return [256, 256, espejo(256, `<path d="${ala}" fill="#7a3fb5" ${T}/><path d="${nervio}" fill="none" stroke="#5b2a8f" stroke-width="5" stroke-linecap="round"/>
    <path d="M98 108 L88 62 L122 92 Z" fill="#9a58d6" ${T}/><path d="M100 96 L96 76 L111 90 Z" fill="#f2a3c7"/>`)
    + `<ellipse cx="128" cy="140" rx="42" ry="48" fill="#9a58d6" ${T}/><ellipse cx="128" cy="164" rx="25" ry="20" fill="#c08bea"/>`
    + espejo(256, `<ellipse cx="111" cy="126" rx="13" ry="15" fill="#ffe45c" ${F}/><circle cx="115" cy="129" r="6" fill="${C}"/><path d="M95 107 L121 117" ${F}/>`)
    + `<path d="M108 152 Q128 166 148 152" fill="none" ${F}/><path d="M114 155 l5 13 l6 -10 Z M131 158 l6 10 l5 -13 Z" fill="#fff" stroke="${C}" stroke-width="2"/>`];
}

function condor(p) {
  const ala = p === 1
    ? 'M148 108 C118 70 78 44 44 34 L10 12 L22 42 L4 44 L26 64 L10 74 L38 86 L26 98 C64 118 108 130 148 138 Z'
    : 'M148 100 C112 92 74 104 46 124 L12 144 L34 148 L20 168 L46 162 L38 184 L62 170 L62 190 C92 168 120 150 148 146 Z';
  const banda = p === 1 ? 'M132 112 C104 88 78 74 52 66 L62 84 C88 100 110 114 130 124 Z' : 'M134 112 C108 110 82 120 62 136 L78 148 C96 134 116 126 134 126 Z';
  return [320, 210, espejo(320, `<path d="${ala}" fill="#37304a" ${T}/><path d="${banda}" fill="#f1eef7"/>`)
    + `<path d="M140 160 L132 202 L160 188 L188 202 L180 160 Z" fill="#2a2438" ${T}/>
    <ellipse cx="160" cy="124" rx="34" ry="46" fill="#37304a" ${T}/><path d="M128 98 Q136 116 146 106 Q153 120 160 108 Q167 120 174 106 Q184 116 192 98 Q176 80 160 80 Q144 80 128 98 Z" fill="#fff" ${F}/>
    <ellipse cx="160" cy="66" rx="25" ry="26" fill="#e2705f" ${T}/><path d="M150 42 Q156 26 170 36 Q176 42 168 46 Z" fill="#b8423c" ${F}/>
    <path d="M148 72 Q160 62 172 72 L164 96 Q160 102 156 96 Z" fill="#ffe0a3" ${F}/>`
    + espejo(320, `<circle cx="147" cy="62" r="6.5" fill="#fff" stroke="${C}" stroke-width="3"/><circle cx="148.5" cy="63" r="3" fill="${C}"/><path d="M137 50 L153 57" ${F}/>`)];
}

function avispa(p) {
  const alas = p === 1
    ? '<ellipse cx="112" cy="60" rx="24" ry="50" transform="rotate(-18 112 60)"/><ellipse cx="146" cy="62" rx="20" ry="44" transform="rotate(20 146 62)"/>'
    : '<ellipse cx="88" cy="88" rx="24" ry="50" transform="rotate(-62 88 88)"/><ellipse cx="110" cy="74" rx="20" ry="44" transform="rotate(-34 110 74)"/>';
  return [256, 220, `<defs><clipPath id="ab"><ellipse cx="84" cy="146" rx="60" ry="38" transform="rotate(-14 84 146)"/></clipPath></defs>
    <path d="M32 152 L4 176 L38 176 Z" fill="#efe6ff" ${T}/>
    <g clip-path="url(#ab)"><rect width="256" height="256" fill="#ffc933"/><g fill="${C}"><path d="M44 90 h16 l-6 120 h-16 Z M76 90 h16 l-6 120 h-16 Z M108 90 h16 l-6 120 h-16 Z"/></g><ellipse cx="80" cy="120" rx="60" ry="12" fill="#fff" opacity=".35"/></g>
    <ellipse cx="84" cy="146" rx="60" ry="38" transform="rotate(-14 84 146)" fill="none" ${T}/>
    <path d="M120 166 l-8 26 M140 168 l0 28 M156 162 l10 24" fill="none" ${F}/>
    <g fill="#dff3ff" fill-opacity=".85" ${F}>${alas}</g>
    <circle cx="140" cy="132" r="28" fill="#e79a1d" ${T}/>
    <circle cx="190" cy="122" r="38" fill="#ffc933" ${T}/><path d="M196 86 Q206 58 230 56 M180 86 Q182 56 200 44" fill="none" ${F}/>
    <ellipse cx="200" cy="118" rx="15" ry="18" fill="#fff" ${F}/><circle cx="206" cy="121" r="8" fill="${C}"/><path d="M178 96 L214 108" ${T}/><path d="M194 146 Q208 152 218 142" fill="none" ${F}/>`];
}

function mono(p) {
  const brazo = p === 1
    ? '<path d="M166 160 Q206 160 206 126" fill="none" stroke="#2b1438" stroke-width="34" stroke-linecap="round"/><path d="M166 160 Q206 160 206 126" fill="none" stroke="#9c6236" stroke-width="20" stroke-linecap="round"/><g transform="translate(208,100)">COCO</g>'
    : '<path d="M166 156 Q214 130 206 66" fill="none" stroke="#2b1438" stroke-width="34" stroke-linecap="round"/><path d="M166 156 Q214 130 206 66" fill="none" stroke="#9c6236" stroke-width="20" stroke-linecap="round"/><g transform="translate(206,40)">COCO</g>';
  const coco = `<circle r="24" fill="#7a4a26" ${T}/><circle cx="-6" cy="-6" r="3.5" fill="${C}"/><circle cx="7" cy="-7" r="3.5" fill="${C}"/><circle cx="1" cy="5" r="3.5" fill="${C}"/>`;
  const boca = p === 1 ? `<path d="M100 118 Q118 130 136 118" fill="none" ${F}/>` : `<path d="M98 114 Q118 112 138 114 Q134 138 118 138 Q102 138 98 114 Z" fill="#8c2f3a" ${F}/><path d="M106 116 h24 v6 h-24 Z" fill="#fff"/>`;
  return [256, 256, `<path d="M72 214 Q20 218 22 170 Q24 138 52 148 Q66 156 54 170" fill="none" stroke="${C}" stroke-width="26" stroke-linecap="round"/><path d="M72 214 Q20 218 22 170 Q24 138 52 148 Q66 156 54 170" fill="none" stroke="#9c6236" stroke-width="12" stroke-linecap="round"/>
    ${brazo.replace('COCO', coco)}
    <ellipse cx="118" cy="190" rx="50" ry="54" fill="#9c6236" ${T}/><ellipse cx="118" cy="200" rx="29" ry="34" fill="#eac08d"/>
    <path d="M80 164 Q56 190 74 216" fill="none" stroke="${C}" stroke-width="32" stroke-linecap="round"/><path d="M80 164 Q56 190 74 216" fill="none" stroke="#9c6236" stroke-width="18" stroke-linecap="round"/>
    <ellipse cx="90" cy="238" rx="27" ry="13" fill="#c98e5a" ${T}/><ellipse cx="150" cy="238" rx="27" ry="13" fill="#c98e5a" ${T}/>
    <circle cx="62" cy="86" r="20" fill="#9c6236" ${T}/><circle cx="62" cy="86" r="9" fill="#eac08d"/><circle cx="174" cy="86" r="20" fill="#9c6236" ${T}/><circle cx="174" cy="86" r="9" fill="#eac08d"/>
    <circle cx="118" cy="84" r="54" fill="#9c6236" ${T}/><path d="M110 34 Q104 14 122 10 Q118 22 130 20 Q126 28 128 34 Z" fill="#9c6236" ${F}/>
    <path d="M118 62 Q100 44 84 60 Q72 78 84 96 Q82 132 118 134 Q154 132 152 96 Q164 78 152 60 Q136 44 118 62 Z" fill="#eac08d"/>
    <ellipse cx="100" cy="82" rx="9" ry="12" fill="${C}"/><ellipse cx="136" cy="82" rx="9" ry="12" fill="${C}"/><circle cx="103" cy="78" r="3.5" fill="#fff"/><circle cx="139" cy="78" r="3.5" fill="#fff"/>
    <path d="M84 62 L108 70 M152 62 L128 70" fill="none" ${F}/><path d="M112 100 l4 3 M124 100 l-4 3" ${F}/>${boca}`];
}

function llama(p) {
  const patas = p === 1
    ? 'M58 180 v66 h20 v-60 Z M84 186 v60 h18 v-58 Z M126 186 v60 h18 v-58 Z M150 180 v66 h20 v-64 Z'
    : 'M56 180 l-6 66 h20 l8 -60 Z M86 186 l6 60 h18 l-6 -58 Z M126 186 l-6 60 h18 l8 -58 Z M150 180 l6 66 h20 l-6 -64 Z';
  const cara = p === 1
    ? `<path d="M214 72 Q226 76 236 70" fill="none" ${F}/>`
    : `<ellipse cx="236" cy="72" rx="9" ry="8" fill="#8c2f3a" ${F}/>`;
  const oreja = p === 1 ? 'M164 36 Q156 8 168 4 Q182 12 182 34 Z' : 'M162 40 Q144 18 152 8 Q170 8 180 34 Z';
  return [256, 256, `<path d="${patas}" fill="#e6dac4" ${T}/>
    <path d="M42 138 Q16 130 20 108 Q38 104 52 122 Z" fill="#fbf4e6" ${T}/>
    <path d="M46 130 Q44 108 66 110 Q80 96 98 106 Q118 94 134 106 Q146 100 148 88 L150 52 Q156 28 184 30 Q204 34 208 48 L236 54 Q248 60 244 74 Q238 86 218 84 L202 86 Q192 96 190 116 Q192 150 180 168 Q184 190 162 192 Q150 204 134 194 Q116 206 100 194 Q80 204 70 192 Q44 190 50 166 Q38 148 46 130 Z" fill="#fbf4e6" ${T}/>
    <path d="M60 182 Q80 194 100 184 Q120 194 138 184 Q160 190 170 172" fill="none" stroke="#dccbaa" stroke-width="6" stroke-linecap="round"/>
    <path d="M76 103 Q104 96 132 103 L138 158 Q106 168 72 158 Z" fill="#d8345f" ${T}/><path d="M75 118 Q105 111 134 118 M73 144 Q105 153 137 144" fill="none" stroke="#ffcf3f" stroke-width="7"/><path d="M78 131 l9 -7 l9 7 l9 -7 l9 7 l9 -7 l9 7" fill="none" stroke="#43c6b8" stroke-width="6" stroke-linejoin="round"/>
    <path d="${oreja}" fill="#fbf4e6" ${T}/><path d="M186 32 Q186 8 198 6 Q208 18 200 38 Z" fill="#fbf4e6" ${T}/>
    <path d="M154 94 Q172 104 190 100" fill="none" stroke="#d8345f" stroke-width="10"/><circle cx="184" cy="108" r="7" fill="#ffcf3f" ${F}/>
    <ellipse cx="200" cy="54" rx="6.5" ry="8.5" fill="${C}"/><circle cx="202" cy="51" r="2.5" fill="#fff"/><path d="M188 42 L208 44" ${F}/><circle cx="234" cy="62" r="2.5" fill="${C}"/>${cara}`];
}

function serpiente(p) {
  const d = p === 1 ? 'M20 108 Q44 66 74 92 T136 92 T196 88 Q214 64 244 62' : 'M20 96 Q46 120 76 92 T138 90 T198 94 Q220 88 244 62';
  return [320, 140, `<path d="${d}" fill="none" stroke="${C}" stroke-width="44" stroke-linecap="round"/><path d="${d}" fill="none" stroke="#8fc42b" stroke-width="29" stroke-linecap="round"/><path d="${d}" fill="none" stroke="#f0d94a" stroke-width="13" stroke-dasharray="3 25" stroke-linecap="round"/>
    ${p === 1 ? `<path d="M290 66 q14 0 20 -8 M290 66 q14 2 20 10" fill="none" stroke="#e0385a" stroke-width="6" stroke-linecap="round"/>` : ''}
    <path d="M222 58 Q226 26 260 26 Q294 30 298 56 Q296 80 262 82 Q230 84 222 58 Z" fill="#8fc42b" ${T}/><path d="M256 72 Q280 74 294 60" fill="none" ${F}/>
    <ellipse cx="264" cy="46" rx="11" ry="13" fill="#ffe45c" ${F}/><ellipse cx="267" cy="47" rx="3.5" ry="9" fill="${C}"/><path d="M246 30 L278 38" ${F}/>`];
}

// Inspirado en las máscaras de la Diablada de Oruro: cuernos, ojos saltones y corona.
function diablillo(p) {
  const y = p === 1 ? 0 : 8;
  return [256, 256, espejo(256, `<path d="M84 82 Q40 ${84 - y} 34 ${48 - y} Q30 ${24 - y} 50 ${12 - y / 2} Q48 ${44 - y} 72 48 Q96 50 108 70 Z" fill="#ffc933" ${T}/><path d="M42 ${58 - y} l18 -9 M60 76 l12 -20" fill="none" ${F}/><path d="M60 128 L22 ${108 - y} L34 ${144 - y} L62 158 Z" fill="#43c6b8" ${T}/>`)
    + `<path d="M86 220 L76 248 L110 246 L114 226 Z M170 220 L180 248 L146 246 L142 226 Z" fill="#7c1a2c" ${T}/><path d="M128 62 Q206 60 206 136 Q206 190 176 222 Q152 240 128 240 Q104 240 80 222 Q50 190 50 136 Q50 60 128 62 Z" fill="#e23b3b" ${T}/>
    <path d="M92 70 L100 40 L114 58 L128 28 L142 58 L156 40 L164 70 Q128 58 92 70 Z" fill="#ffc933" ${T}/><circle cx="128" cy="56" r="7" fill="#43c6b8" ${F}/>`
    + espejo(256, `<circle cx="94" cy="122" r="28" fill="#fff" ${T}/><circle cx="98" cy="124" r="16" fill="#43c6b8"/><circle cx="100" cy="125" r="8" fill="${C}"/><path d="M62 98 Q84 80 116 102" fill="none" ${T}/><path d="M66 166 q12 -6 18 6 q-2 12 -14 8" fill="none" stroke="#ffc933" stroke-width="6" stroke-linecap="round"/>`)
    + `<path d="M116 150 Q128 140 140 150 L146 164 L110 164 Z" fill="#b02435" ${F}/><path d="M86 180 Q128 ${p === 1 ? 190 : 182} 170 180 Q166 ${p === 1 ? 212 : 222} 128 ${p === 1 ? 214 : 224} Q90 ${p === 1 ? 212 : 222} 86 180 Z" fill="#3a0c1a" ${F}/><path d="M94 184 l7 20 l11 -18 Z M162 184 l-7 20 l-11 -18 Z M118 187 l5 9 l5 -8 l5 8 l5 -9 Z" fill="#fff" stroke="${C}" stroke-width="3" stroke-linejoin="round"/>`];
}

function arana(p) {
  const a = p === 1 ? 0 : 10;
  return [256, 220, espejo(256, `<path d="M92 104 Q52 ${60 - a} 26 ${92 - a} M88 118 Q44 ${98 - a} 10 ${134 - a} M88 134 Q50 ${134 + a} 22 ${178 + a} M98 148 Q74 ${168 + a} 60 ${204 + a}" fill="none" stroke="${C}" stroke-width="13" stroke-linecap="round" stroke-linejoin="round"/>`)
    + `<circle cx="128" cy="112" r="56" fill="#6a3d7c" ${T}/><path d="M106 70 L128 92 L150 70 L142 60 L114 60 Z" fill="#ff8a3c"/><ellipse cx="128" cy="142" rx="38" ry="18" fill="#835096"/>`
    + espejo(256, `<circle cx="106" cy="112" r="17" fill="#fff" ${F}/><circle cx="110" cy="115" r="8" fill="${C}"/><circle cx="88" cy="88" r="7" fill="#fff" stroke="${C}" stroke-width="4"/><path d="M90 92 L118 102" ${F}/>`)
    + `<path d="M114 144 l5 18 l7 -14 Z M130 148 l7 14 l5 -18 Z" fill="#fff" stroke="${C}" stroke-width="4" stroke-linejoin="round"/>`];
}

function pez(color, claro, oscuro) {
  return function (p) {
    const y = p === 1 ? 0 : 16;
    return [256, 256, espejo(256, `<path d="M62 140 Q28 ${112 + y} 10 ${130 + y * 2} Q24 ${146 + y} 18 ${170 + y} Q44 ${180 + y} 68 164 Z" fill="${oscuro}" ${T}/>`)
      + `<path d="M92 66 L98 18 L120 40 L136 8 L148 42 L172 24 L166 68 Z" fill="${oscuro}" ${T}/><path d="M104 226 L92 250 L128 240 L164 250 L152 226 Z" fill="${oscuro}" ${T}/>
      <circle cx="128" cy="144" r="80" fill="${color}" ${T}/><path d="M72 182 Q128 236 184 182 Q170 220 128 220 Q86 220 72 182 Z" fill="${claro}"/>`
      + espejo(256, `<circle cx="96" cy="118" r="24" fill="#fff" ${F}/><circle cx="102" cy="121" r="11" fill="${C}"/><circle cx="98" cy="116" r="4" fill="#fff"/><path d="M68 92 L114 104" ${T}/>`)
      + `<path d="M70 160 Q128 ${p === 1 ? 182 : 168} 186 160 Q180 ${p === 1 ? 198 : 212} 128 ${p === 1 ? 202 : 216} Q76 ${p === 1 ? 198 : 212} 70 160 Z" fill="#5a1430" ${F}/><path d="M80 165 l9 19 l12 -15 l11 18 l16 -16 l16 16 l11 -18 l12 15 l9 -19 Q128 180 80 165 Z" fill="#fff" stroke="${C}" stroke-width="3" stroke-linejoin="round"/>`];
  };
}

function nube() {
  return [320, 150, `<path d="M58 130 Q14 128 18 94 Q22 66 54 68 Q62 26 106 30 Q126 4 164 12 Q196 18 204 42 Q244 30 260 64 Q304 62 304 98 Q300 130 262 130 Z" fill="#f4f6ff" stroke="#8b86b5" stroke-width="7" stroke-linejoin="round"/><path d="M40 112 Q70 124 98 110 Q130 126 164 110 Q200 126 232 110 Q262 122 288 106 Q286 124 258 124 L60 124 Q42 124 40 112 Z" fill="#cdd2f0"/><path d="M82 62 Q92 44 112 46 M150 32 Q168 26 182 38" fill="none" stroke="#fff" stroke-width="8" stroke-linecap="round"/>`];
}

function arbusto(p) {
  const o = p === 1 ? 14 : 3;
  return [256, 170, `<path d="M34 164 Q4 150 18 118 Q8 88 42 80 Q46 42 88 48 Q106 14 144 26 Q176 14 190 48 Q226 46 224 84 Q252 98 238 124 Q250 152 222 164 Z" fill="#3f8f35" ${T}/><path d="M52 104 q12 -22 32 -12 M108 64 q14 -20 34 -8 M172 88 q16 -16 30 0 M72 144 q12 -14 28 -4 M164 142 q14 -14 28 0" fill="none" stroke="#7cc95a" stroke-width="8" stroke-linecap="round"/>
    <circle cx="58" cy="128" r="7" fill="#e8413f" ${F}/><circle cx="196" cy="118" r="7" fill="#e8413f" ${F}/><circle cx="150" cy="58" r="7" fill="#e8413f" ${F}/>
    <ellipse cx="130" cy="108" rx="52" ry="26" fill="#1c3a22"/><ellipse cx="110" cy="108" rx="13" ry="${o}" fill="#ffe45c"/><ellipse cx="150" cy="108" rx="13" ry="${o}" fill="#ffe45c"/>${p === 1 ? `<ellipse cx="113" cy="108" rx="4" ry="10" fill="${C}"/><ellipse cx="153" cy="108" rx="4" ry="10" fill="${C}"/>` : ''}`];
}

function piedra() {
  return [256, 256, `<path d="M128 8 Q176 4 208 38 Q248 66 248 122 Q252 180 212 212 Q180 250 126 248 Q70 250 40 212 Q6 178 8 124 Q6 70 44 42 Q80 8 128 8 Z" fill="#a89a94" ${T}/><path d="M40 190 Q80 236 134 232 Q196 230 222 180 Q240 140 230 100 Q262 190 196 224 Q110 264 40 190 Z" fill="#7d6f74"/><path d="M60 70 Q82 40 118 36" fill="none" stroke="#d3c8c0" stroke-width="12" stroke-linecap="round"/>
    <path d="M150 50 L132 86 L156 110 L144 138 M60 130 L92 146 L88 178 M180 150 L204 160" fill="none" ${F}/><ellipse cx="190" cy="90" rx="15" ry="11" fill="#86787c"/><ellipse cx="116" cy="186" rx="17" ry="12" fill="#86787c"/><ellipse cx="70" cy="102" rx="10" ry="8" fill="#86787c"/>`];
}

function roca() {
  return [256, 205, `<path d="M18 40 L62 10 L120 18 L178 8 L236 36 L246 92 L206 128 L190 172 L148 198 L112 176 L72 186 L48 130 L10 98 Z" fill="#b59a84" ${T}/><path d="M18 40 L62 10 L120 18 L178 8 L236 36 L180 58 L120 48 L66 62 Z" fill="#d6c0a8"/><path d="M206 128 L190 172 L148 198 L142 130 L180 58 L236 36 L246 92 Z" fill="#8f7568" opacity=".75"/><path d="M66 62 L80 118 L112 176 M80 118 L142 130 L180 58" fill="none" ${F}/>`];
}

function guardian(p) {
  let rayos = '';
  for (let i = 0; i < 16; i++) {
    const largo = (i + p) % 2 === 0 ? 192 : 168;
    rayos += `<path d="M182 ${200 - 122} L200 ${200 - largo} L218 ${200 - 122} Z" transform="rotate(${i * 22.5} 200 200)" fill="${i % 2 ? '#ffb52e' : '#ff7a2e'}" ${F}/>`;
  }
  return [400, 400, `${rayos}<circle cx="200" cy="200" r="128" fill="#ffd45c" ${T}/><circle cx="200" cy="200" r="112" fill="#2c2350" ${T}/><path d="M110 150 A104 104 0 0 1 262 116 A120 120 0 0 0 120 246 A104 104 0 0 1 110 150 Z" fill="#4b3d80"/>
    <path d="M142 122 L142 96 L166 96 L166 82 L188 82 L188 68 L212 68 L212 82 L234 82 L234 96 L258 96 L258 122 Z" fill="#ffd45c" ${F}/><circle cx="200" cy="102" r="10" fill="#43c6b8" ${F}/>`
    + espejo(400, `<path d="M122 170 L186 200 Q180 232 152 230 Q122 220 122 170 Z" fill="#ff4b33" ${F}/><circle cx="158" cy="206" r="8" fill="#fff3a0"/><path d="M108 206 l12 6 l-8 12 l12 6" fill="none" stroke="#43c6b8" stroke-width="6" stroke-linejoin="round" stroke-linecap="round"/>`)
    + `<path d="M140 ${p === 1 ? 250 : 246} Q200 ${p === 1 ? 276 : 268} 260 ${p === 1 ? 250 : 246} Q248 ${p === 1 ? 284 : 300} 200 ${p === 1 ? 288 : 304} Q152 ${p === 1 ? 284 : 300} 140 ${p === 1 ? 250 : 246} Z" fill="#12091f" ${F}/><path d="M152 256 l12 16 l12 -10 l12 14 l12 -11 l12 11 l12 -14 l12 10 l12 -16 Q200 276 152 256 Z" fill="#fff"/>`];
}

const lista = {
  Murcielago: [murcielago, 2], Condor: [condor, 2], Avispa: [avispa, 2], Mono: [mono, 2], Llama: [llama, 2],
  Serpiente: [serpiente, 2], Diablillo: [diablillo, 2], Arana: [arana, 2],
  PezLava: [pez('#f2602c', '#ffb04a', '#b8321f'), 2], PezAgua: [pez('#3d8fe0', '#9fdcff', '#2459a8'), 2], PezVeneno: [pez('#6cbf3a', '#cdf07a', '#3c7f2a'), 2],
  Nube: [nube, 1], Arbusto: [arbusto, 2], PiedraRedonda: [piedra, 1], Roca: [roca, 1], Guardian: [guardian, 2]
};

fs.mkdirSync(salida, { recursive: true });
const temporal = process.argv[2];
const columnas = 6;
const celda = 410;
const piezas = [];
let html = '<html><body style="margin:0;background:transparent">';
for (const nombre of Object.keys(lista)) {
  for (let p = 1; p <= lista[nombre][1]; p++) {
    const [w, h, s] = lista[nombre][0](p);
    const x = (piezas.length % columnas) * celda;
    const y = Math.floor(piezas.length / columnas) * celda;
    piezas.push({ archivo: nombre + '_' + p + '.png', x, y, w, h });
    html += `<svg xmlns="http://www.w3.org/2000/svg" width="${w}" height="${h}" style="position:absolute;left:${x}px;top:${y}px">${s}</svg>`;
  }
}
fs.writeFileSync(path.join(temporal, 'enemigos.html'), html + '</body></html>');
const alto = Math.ceil(piezas.length / columnas) * celda;
const hoja = path.join(temporal, 'enemigos.png');
execFileSync('C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', ['--headless', '--disable-gpu', '--hide-scrollbars', '--force-device-scale-factor=1', '--default-background-color=00000000', '--user-data-dir=' + path.join(temporal, 'perfil_edge'), `--window-size=${columnas * celda},${alto}`, '--screenshot=' + hoja, 'file:///' + path.join(temporal, 'enemigos.html').replace(/\\/g, '/')], { stdio: 'ignore' });
for (const z of piezas) {
  execFileSync('ffmpeg', ['-v', 'error', '-y', '-i', hoja, '-vf', `crop=${z.w}:${z.h}:${z.x}:${z.y}`, '-pix_fmt', 'rgba', path.join(salida, z.archivo)]);
}
console.log(piezas.length + ' dibujos');
