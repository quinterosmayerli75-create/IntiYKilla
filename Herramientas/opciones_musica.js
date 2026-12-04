// =====================================================================
// opciones_musica.js
// Proyecto: Inti y Killa
// Descripción: Crea cinco estilos de música de muestra para ELEGIR cuál usar
//              de fondo en el juego. Usa los mismos instrumentos sintetizados
//              que generar_sonidos.js.
// Uso:         node Herramientas/opciones_musica.js <carpeta de salida>
// =====================================================================

const fs = require('fs');
const path = require('path');
const s = require('./generar_sonidos.js');

const salida = process.argv[2] || path.join(__dirname, 'muestras');
fs.mkdirSync(salida, { recursive: true });

function guardar(nombre, buffer) {
  let maximo = 0;
  for (let i = 0; i < buffer.length; i++) { maximo = Math.max(maximo, Math.abs(buffer[i])); }
  const factor = maximo > 0 ? 0.6 / maximo : 1;
  const datos = Buffer.alloc(44 + buffer.length * 2);
  datos.write('RIFF', 0); datos.writeUInt32LE(36 + buffer.length * 2, 4); datos.write('WAVE', 8);
  datos.write('fmt ', 12); datos.writeUInt32LE(16, 16); datos.writeUInt16LE(1, 20); datos.writeUInt16LE(1, 22);
  datos.writeUInt32LE(s.frecuenciaMuestreo, 24); datos.writeUInt32LE(s.frecuenciaMuestreo * 2, 28);
  datos.writeUInt16LE(2, 32); datos.writeUInt16LE(16, 34); datos.write('data', 36); datos.writeUInt32LE(buffer.length * 2, 40);
  for (let i = 0; i < buffer.length; i++) {
    datos.writeInt16LE(Math.round(Math.max(-1, Math.min(1, buffer[i] * factor)) * 32767), 44 + i * 2);
  }
  fs.writeFileSync(path.join(salida, nombre + '.wav'), datos);
  console.log('  ' + nombre + '.wav');
}

// Toca una lista de notas (null = silencio), una por cada "paso" de tiempo.
function tocar(b, notas, inicio, paso, instrumento, azar, volumen) {
  notas.forEach(function (nota, i) {
    if (nota === null) { return; }
    const t = inicio + i * paso;
    const f = s.frecuenciaDeNota(nota);
    if (instrumento === 'quena') {
      s.sumarTono(b, t, paso * 1.8, { forma: 'flauta', frecuencia: f, ataque: 0.03, caida: 0.6, volumen: 0.3 * volumen, vibrato: true, cola: true });
    } else if (instrumento === 'cuerda') {
      s.sumarCuerda(b, t, f, paso * 3, 0.55 * volumen, azar);
    } else if (instrumento === 'pizzicato') {
      s.sumarCuerda(b, t, f, paso * 0.9, 0.7 * volumen, azar);
    } else if (instrumento === 'chip') {
      s.sumarTono(b, t, paso * 0.9, { forma: 'cuadrada', frecuencia: f, ataque: 0.002, caida: 0.25, volumen: 0.22 * volumen, cola: true });
    } else if (instrumento === 'chipBajo') {
      s.sumarTono(b, t, paso * 0.9, { forma: 'triangular', frecuencia: f, ataque: 0.002, caida: 0.4, volumen: 0.45 * volumen, cola: true });
    } else if (instrumento === 'metal') {
      s.sumarTono(b, t, paso * 1.9, { forma: 'sierra', frecuencia: f, ataque: 0.03, caida: 0.5, volumen: 0.16 * volumen, cola: true });
      s.sumarTono(b, t, paso * 1.9, { forma: 'sierra', frecuencia: f * 1.004, ataque: 0.03, caida: 0.5, volumen: 0.16 * volumen, cola: true });
    } else if (instrumento === 'colchon') {
      s.sumarTono(b, t, paso * 4, { forma: 'seno', frecuencia: f, ataque: 0.5, caida: 3, volumen: 0.14 * volumen, cola: true });
    } else {
      s.sumarTono(b, t, paso * 0.9, { forma: 'triangular', frecuencia: f, caida: 0.3, volumen: 0.4 * volumen, cola: true });
    }
  });
}

function bombo(b, t) { s.sumarTono(b, t, 0.25, { forma: 'seno', frecuencia: 100, frecuenciaFinal: 45, caida: 0.08, volumen: 0.7, cola: true }); }
function caja(b, t, azar) { s.sumarRuido(b, t, 0.18, 0.5, 0.05, 0.7, azar); }
function platillo(b, t, azar) { s.sumarRuido(b, t, 0.05, 0.15, 0.015, 0.95, azar); }

// Repite una lista varias veces.
function repetir(lista, veces) { let r = []; for (let i = 0; i < veces; i++) { r = r.concat(lista); } return r; }

// ---------- A: Huayño alegre (charango, quena y bombo) ----------
function huayno() {
  const azar = s.crearAzar(101);
  const paso = 60 / 128 / 2;
  const melodia = [76, 76, 74, 72, 74, 72, 69, null, 72, 74, 76, 79, 76, 74, 72, null,
    76, 76, 74, 72, 74, 72, 69, 67, 69, 72, 69, 67, 69, null, 69, null];
  const total = melodia.length * 2;
  const b = s.crearBuffer(total * paso + 0.5);
  tocar(b, repetir(melodia, 2), 0, paso, 'quena', azar, 1);
  const acordes = [45, 48, 43, 45];
  for (let compas = 0; compas < total / 8; compas++) {
    const raizNota = acordes[compas % 4];
    const t0 = compas * 8 * paso;
    [0, 3, 4, 6].forEach(function (c) {
      [12, 19, 24, 27].forEach(function (intervalo, k) { s.sumarCuerda(b, t0 + c * paso + k * 0.012, s.frecuenciaDeNota(raizNota + intervalo), 0.5, 0.16, azar); });
    });
    [0, 3, 4].forEach(function (c) { bombo(b, t0 + c * paso); });
    tocar(b, [raizNota, null, null, null, raizNota + 7, null, null, null], t0, paso, 'cuerda', azar, 0.8);
  }
  s.aplicarEco(b, paso * 1.5, 0.15);
  guardar('A_Huayno_alegre', b);
}

// ---------- B: Retro 8 bits (como los juegos clásicos) ----------
function retro() {
  const azar = s.crearAzar(202);
  const paso = 60 / 140 / 2;
  const melodia = [72, 76, 79, 76, 77, 76, 74, null, 72, 74, 76, 72, 71, 72, 74, null,
    76, 79, 84, 79, 81, 79, 77, 76, 74, 76, 72, 71, 72, null, 72, null];
  const total = melodia.length * 2;
  const b = s.crearBuffer(total * paso + 0.5);
  tocar(b, repetir(melodia, 2), 0, paso, 'chip', azar, 1);
  const bajos = [48, 43, 45, 41];
  for (let compas = 0; compas < total / 8; compas++) {
    const raizNota = bajos[compas % 4];
    const t0 = compas * 8 * paso;
    tocar(b, [raizNota, raizNota + 12, raizNota + 7, raizNota + 12, raizNota, raizNota + 12, raizNota + 7, raizNota + 12], t0, paso, 'chipBajo', azar, 1);
    bombo(b, t0); caja(b, t0 + 2 * paso, azar); bombo(b, t0 + 4 * paso); caja(b, t0 + 6 * paso, azar);
    for (let c = 0; c < 8; c++) { platillo(b, t0 + c * paso, azar); }
  }
  guardar('B_Retro_8_bits', b);
}

// ---------- C: Travesura (misteriosa y graciosa, para un juego "troll") ----------
function travesura() {
  const azar = s.crearAzar(303);
  const paso = 60 / 112 / 2;
  const melodia = [69, null, 70, 71, 72, null, 71, 70, 69, null, 64, null, 65, 64, null, null,
    69, null, 70, 71, 72, null, 76, 75, 74, null, 71, null, 69, null, null, null];
  const bajo = [45, null, 52, null, 48, null, 52, null, 45, null, 52, null, 47, null, 52, null];
  const total = melodia.length * 2;
  const b = s.crearBuffer(total * paso + 0.5);
  tocar(b, repetir(melodia, 2), 0, paso, 'pizzicato', azar, 1);
  tocar(b, repetir(bajo, 4), 0, paso, 'pizzicato', azar, 0.9);
  for (let c = 0; c < total; c += 2) { platillo(b, c * paso, azar); }
  for (let c = 0; c < total; c += 8) { bombo(b, c * paso); }
  s.aplicarEco(b, paso, 0.2);
  guardar('C_Travesura', b);
}

// ---------- D: Andino tranquilo (suave, para concentrarse) ----------
function tranquilo() {
  const azar = s.crearAzar(404);
  const paso = 60 / 72 / 2;
  const melodia = [69, null, 72, null, 74, 76, 74, null, 72, null, 69, null, 67, null, 69, null,
    76, null, 79, null, 76, 74, 72, null, 74, null, 72, 69, 69, null, null, null];
  const total = melodia.length;
  const b = s.crearBuffer(total * paso + 2);
  tocar(b, melodia, 0, paso, 'quena', azar, 1);
  const acordes = [57, 53, 60, 55];
  for (let compas = 0; compas < total / 8; compas++) {
    const t0 = compas * 8 * paso;
    [0, 7, 12].forEach(function (intervalo) { tocar(b, [acordes[compas % 4] + intervalo], t0, paso * 2, 'colchon', azar, 1); });
    tocar(b, [acordes[compas % 4] + 12, null, acordes[compas % 4] + 19, null, acordes[compas % 4] + 24, null, acordes[compas % 4] + 19, null], t0, paso, 'cuerda', azar, 0.5);
  }
  s.aplicarEco(b, paso * 1.5, 0.35);
  guardar('D_Andino_tranquilo', b);
}

// ---------- E: Aventura épica (con tambores, para los mundos difíciles) ----------
function epica() {
  const azar = s.crearAzar(505);
  const paso = 60 / 118 / 2;
  const melodia = [69, null, 69, 72, 76, null, 74, 72, 74, null, 76, null, 77, 76, 74, null,
    72, null, 72, 74, 76, null, 79, 81, 79, 76, 74, 72, 69, null, null, null];
  const total = melodia.length * 2;
  const b = s.crearBuffer(total * paso + 0.5);
  tocar(b, repetir(melodia, 2), 0, paso, 'metal', azar, 1);
  const bajos = [45, 41, 43, 40];
  for (let compas = 0; compas < total / 8; compas++) {
    const raizNota = bajos[compas % 4];
    const t0 = compas * 8 * paso;
    tocar(b, repetir([raizNota], 8), t0, paso, 'chipBajo', azar, 0.9);
    [0, 12, 19].forEach(function (intervalo) { tocar(b, [raizNota + 12 + intervalo], t0, paso * 2, 'colchon', azar, 0.8); });
    bombo(b, t0); bombo(b, t0 + 3 * paso); caja(b, t0 + 4 * paso, azar); bombo(b, t0 + 6 * paso); caja(b, t0 + 7 * paso, azar);
  }
  s.aplicarEco(b, paso * 1.5, 0.2);
  guardar('E_Aventura_epica', b);
}

console.log('Creando muestras en ' + salida);
huayno();
retro();
travesura();
tranquilo();
epica();
console.log('Listo.');
