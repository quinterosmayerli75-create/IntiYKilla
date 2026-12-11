// =====================================================================
// separar_puertas.js
// Proyecto: Inti y Killa
// Descripción: De PuertaFuego.png y PuertaAgua.png saca la hoja de madera
//              (_Hoja) y dibuja el interior que se ve al abrirla (_Interior).
//              Las piezas conservan el lienzo original para que calcen exacto.
// Uso: node separar_puertas.js   (necesita ffmpeg)
// =====================================================================
const { execFileSync } = require('child_process');
const path = require('path');
const dir = path.join(__dirname, '..', 'Assets', '_Proyecto', '03_Sprites', 'Niveles') + path.sep;

// Forma de la hoja: lados rectos y arco de media elipse arriba.
const puertas = {
  PuertaFuego: { w: 458, h: 674, izq: 154, der: 379, arriba: 150, hombros: 300, abajoIzq: 642, abajoDer: 642, luz: [255, 170, 70] },
  PuertaAgua: { w: 458, h: 674, izq: 151, der: 382, arriba: 147, hombros: 300, abajoIzq: 646, abajoDer: 636, esquina: 8, luz: [90, 200, 255] }
};

// margen agranda la forma unos píxeles: el interior debe tapar del todo a la hoja
// pintada en la imagen original, sin dejar un borde de color.
function dentro(original, x, y, margen) {
  const p = { ...original, izq: original.izq - margen, der: original.der + margen, arriba: original.arriba - margen, abajoIzq: original.abajoIzq + margen / 2, abajoDer: original.abajoDer + margen / 2 };
  if (y > p.h * 0.84 && original.esquina && x < original.izq + original.esquina) return 0;
  const t = (x - p.izq) / (p.der - p.izq);
  if (t < 0 || t > 1) return 0;
  if (y > p.abajoIzq + (p.abajoDer - p.abajoIzq) * t) return 0;
  if (y >= p.hombros) return 1;
  const centro = (p.izq + p.der) / 2, rx = (p.der - p.izq) / 2, ry = p.hombros - p.arriba;
  const d = Math.sqrt(((x - centro) / rx) ** 2 + ((y - p.hombros) / ry) ** 2);
  return Math.max(0, Math.min(1, (1 - d) * 60));
}

for (const nombre of Object.keys(puertas)) {
  const p = puertas[nombre];
  const origen = execFileSync('ffmpeg', ['-v', 'error', '-i', dir + nombre + '.png', '-f', 'rawvideo', '-pix_fmt', 'rgba', '-'], { maxBuffer: 1e8 });
  const hoja = Buffer.from(origen), interior = Buffer.alloc(origen.length);
  for (let y = 0; y < p.h; y++) for (let x = 0; x < p.w; x++) {
    const i = (y * p.w + x) * 4, m = dentro(p, x, y, 6);
    hoja[i + 3] = origen[i + 3] * dentro(p, x, y, 0);
    if (m > 0) {
      // Oscuro en los bordes y con una luz del color del elemento al fondo.
      const dx = (x - (p.izq + p.der) / 2) / ((p.der - p.izq) / 2), dy = (y - p.h * 0.62) / (p.h * 0.36);
      const brillo = Math.max(0, 1 - Math.sqrt(dx * dx + dy * dy)) ** 1.3 * 0.85;
      for (let c = 0; c < 3; c++) interior[i + c] = [30, 16, 46][c] * (1 - brillo) + p.luz[c] * brillo;
      interior[i + 3] = 255 * m;
    }
  }
  for (const [datos, fin] of [[hoja, '_Hoja'], [interior, '_Interior']]) execFileSync('ffmpeg', ['-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'rgba', '-s', p.w + 'x' + p.h, '-i', '-', '-frames:v', '1', dir + nombre + fin + '.png'], { input: datos });
}
