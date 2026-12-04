// =====================================================================
// generar_sonidos.js
// Proyecto: Inti y Killa
// Descripción: Crea TODOS los sonidos y la música del juego con síntesis
//              (ondas, ruido y una cuerda pulsada que imita al charango).
//              Así el audio es 100 % propio: no hay licencias que citar.
// Uso:         node Herramientas/generar_sonidos.js
//              Escribe archivos .wav en Assets/_Proyecto/Audio/Efectos y
//              Assets/_Proyecto/Audio/Musica.
// =====================================================================

const fs = require('fs');
const path = require('path');

const frecuenciaMuestreo = 22050; // suficiente para un juego web y ocupa poco
const raiz = path.join(__dirname, '..', 'Assets', '_Proyecto', 'Audio');

// ---------- Utilidades ----------

// Generador de números al azar con semilla: así cada vez sale la misma música.
function crearAzar(semilla) {
  let estado = semilla >>> 0;
  return function () {
    estado = (estado * 1664525 + 1013904223) >>> 0;
    return estado / 4294967296;
  };
}

function crearBuffer(segundos) {
  return new Float32Array(Math.ceil(segundos * frecuenciaMuestreo));
}

// Frecuencia de una nota MIDI (69 = La 440 Hz).
function frecuenciaDeNota(nota) {
  return 440 * Math.pow(2, (nota - 69) / 12);
}

// Envolvente simple: sube en "ataque" segundos y cae de forma exponencial.
function envolvente(t, ataque, caida) {
  if (t < ataque) {
    return t / ataque;
  }
  return Math.exp(-(t - ataque) / caida);
}

// Suma una onda al buffer desde "inicio" (segundos).
function sumarTono(buffer, inicio, duracion, opciones) {
  const desde = Math.floor(inicio * frecuenciaMuestreo);
  const cantidad = Math.floor(duracion * frecuenciaMuestreo);
  let fase = 0;
  for (let i = 0; i < cantidad && desde + i < buffer.length; i++) {
    const t = i / frecuenciaMuestreo;
    const progreso = t / duracion;
    let frecuencia = opciones.frecuencia;
    if (opciones.frecuenciaFinal !== undefined) {
      frecuencia = opciones.frecuencia + (opciones.frecuenciaFinal - opciones.frecuencia) * progreso;
    }
    if (opciones.vibrato) {
      frecuencia = frecuencia * (1 + 0.006 * Math.sin(2 * Math.PI * 5.5 * t));
    }
    fase = fase + 2 * Math.PI * frecuencia / frecuenciaMuestreo;
    let valor;
    if (opciones.forma === 'cuadrada') {
      valor = Math.sin(fase) >= 0 ? 0.6 : -0.6;
    } else if (opciones.forma === 'triangular') {
      valor = (2 / Math.PI) * Math.asin(Math.sin(fase));
    } else if (opciones.forma === 'sierra') {
      valor = ((fase / (2 * Math.PI)) % 1) * 2 - 1;
    } else if (opciones.forma === 'flauta') {
      valor = Math.sin(fase) + 0.25 * Math.sin(2 * fase) + 0.08 * Math.sin(3 * fase);
    } else {
      valor = Math.sin(fase);
    }
    let volumen = envolvente(t, opciones.ataque || 0.005, opciones.caida || duracion);
    if (opciones.cola) {
      // Se apaga suave al final para que no haga "clic".
      volumen = volumen * Math.min(1, (duracion - t) / 0.02);
    }
    buffer[desde + i] += valor * volumen * (opciones.volumen || 0.5);
  }
}

// Ruido blanco con un filtro sencillo (más "suave" cuanto menor el filtro).
function sumarRuido(buffer, inicio, duracion, volumenInicial, caida, filtro, azar) {
  const desde = Math.floor(inicio * frecuenciaMuestreo);
  const cantidad = Math.floor(duracion * frecuenciaMuestreo);
  let anterior = 0;
  for (let i = 0; i < cantidad && desde + i < buffer.length; i++) {
    const t = i / frecuenciaMuestreo;
    const blanco = azar() * 2 - 1;
    anterior = anterior + filtro * (blanco - anterior);
    buffer[desde + i] += anterior * volumenInicial * Math.exp(-t / caida);
  }
}

// Cuerda pulsada (algoritmo de Karplus-Strong): suena parecido a un charango.
function sumarCuerda(buffer, inicio, frecuencia, duracion, volumen, azar) {
  const largo = Math.max(2, Math.round(frecuenciaMuestreo / frecuencia));
  const linea = new Float32Array(largo);
  for (let i = 0; i < largo; i++) {
    linea[i] = azar() * 2 - 1;
  }
  const desde = Math.floor(inicio * frecuenciaMuestreo);
  const cantidad = Math.floor(duracion * frecuenciaMuestreo);
  let indice = 0;
  for (let i = 0; i < cantidad && desde + i < buffer.length; i++) {
    const siguiente = (indice + 1) % largo;
    const valor = linea[indice];
    linea[indice] = 0.497 * (linea[indice] + linea[siguiente]);
    indice = siguiente;
    const final = Math.min(1, (cantidad - i) / (0.02 * frecuenciaMuestreo));
    buffer[desde + i] += valor * volumen * final;
  }
}

// Eco: repite el sonido más bajo unos milisegundos después (da "espacio").
function aplicarEco(buffer, retardo, cantidadEco) {
  const muestras = Math.floor(retardo * frecuenciaMuestreo);
  for (let i = muestras; i < buffer.length; i++) {
    buffer[i] += buffer[i - muestras] * cantidadEco;
  }
}

// Ajusta el volumen para que el pico quede en "pico" y guarda el .wav.
function guardarWav(carpeta, nombre, buffer, pico) {
  let maximo = 0;
  for (let i = 0; i < buffer.length; i++) {
    maximo = Math.max(maximo, Math.abs(buffer[i]));
  }
  const factor = maximo > 0 ? pico / maximo : 1;
  const datos = Buffer.alloc(44 + buffer.length * 2);
  datos.write('RIFF', 0);
  datos.writeUInt32LE(36 + buffer.length * 2, 4);
  datos.write('WAVE', 8);
  datos.write('fmt ', 12);
  datos.writeUInt32LE(16, 16);
  datos.writeUInt16LE(1, 20);
  datos.writeUInt16LE(1, 22);
  datos.writeUInt32LE(frecuenciaMuestreo, 24);
  datos.writeUInt32LE(frecuenciaMuestreo * 2, 28);
  datos.writeUInt16LE(2, 32);
  datos.writeUInt16LE(16, 34);
  datos.write('data', 36);
  datos.writeUInt32LE(buffer.length * 2, 40);
  for (let i = 0; i < buffer.length; i++) {
    const muestra = Math.max(-1, Math.min(1, buffer[i] * factor));
    datos.writeInt16LE(Math.round(muestra * 32767), 44 + i * 2);
  }
  const destino = path.join(raiz, carpeta);
  fs.mkdirSync(destino, { recursive: true });
  fs.writeFileSync(path.join(destino, nombre + '.wav'), datos);
  console.log('  ' + carpeta + '/' + nombre + '.wav  (' + (buffer.length / frecuenciaMuestreo).toFixed(1) + ' s)');
}

// ---------- Efectos ----------

function crearEfectos() {
  const azar = crearAzar(7);
  let b;

  b = crearBuffer(0.18);
  sumarTono(b, 0, 0.18, { forma: 'cuadrada', frecuencia: 280, frecuenciaFinal: 720, caida: 0.09, volumen: 0.4, cola: true });
  guardarWav('Efectos', 'Salto', b, 0.5);

  b = crearBuffer(0.35);
  sumarTono(b, 0, 0.12, { forma: 'seno', frecuencia: 1318, caida: 0.08, volumen: 0.5 });
  sumarTono(b, 0.07, 0.28, { forma: 'seno', frecuencia: 1760, caida: 0.12, volumen: 0.5, cola: true });
  sumarTono(b, 0.07, 0.28, { forma: 'seno', frecuencia: 2637, caida: 0.06, volumen: 0.15, cola: true });
  guardarWav('Efectos', 'Gema', b, 0.55);

  b = crearBuffer(0.1);
  sumarTono(b, 0, 0.1, { forma: 'cuadrada', frecuencia: 190, caida: 0.03, volumen: 0.5, cola: true });
  sumarRuido(b, 0, 0.03, 0.4, 0.01, 0.6, azar);
  guardarWav('Efectos', 'Boton', b, 0.5);

  b = crearBuffer(0.3);
  sumarRuido(b, 0, 0.12, 0.5, 0.05, 0.3, azar);
  sumarTono(b, 0.1, 0.2, { forma: 'seno', frecuencia: 140, frecuenciaFinal: 90, caida: 0.06, volumen: 0.8, cola: true });
  guardarWav('Efectos', 'Palanca', b, 0.55);

  b = crearBuffer(0.8);
  sumarRuido(b, 0, 0.8, 0.6, 0.35, 0.05, azar);
  sumarTono(b, 0, 0.8, { forma: 'seno', frecuencia: 80, frecuenciaFinal: 60, ataque: 0.1, caida: 0.3, volumen: 0.6, cola: true });
  guardarWav('Efectos', 'Compuerta', b, 0.5);

  b = crearBuffer(0.45);
  [72, 76, 79, 84].forEach(function (nota, i) {
    sumarTono(b, i * 0.07, 0.3, { forma: 'triangular', frecuencia: frecuenciaDeNota(nota), caida: 0.12, volumen: 0.45, cola: true });
  });
  guardarWav('Efectos', 'EntrarPuerta', b, 0.5);

  b = crearBuffer(0.7);
  sumarTono(b, 0, 0.6, { forma: 'cuadrada', frecuencia: 620, frecuenciaFinal: 70, caida: 0.3, volumen: 0.45, cola: true });
  sumarRuido(b, 0, 0.3, 0.3, 0.1, 0.4, azar);
  guardarWav('Efectos', 'Muerte', b, 0.55);

  b = crearBuffer(2.4);
  sumarTono(b, 0, 2.4, { forma: 'seno', frecuencia: 55, ataque: 0.8, caida: 1.2, volumen: 0.7, cola: true });
  [57, 64, 69, 72, 76].forEach(function (nota, i) {
    sumarTono(b, 0.2 + i * 0.12, 2.0, { forma: 'flauta', frecuencia: frecuenciaDeNota(nota), ataque: 0.5, caida: 0.9, volumen: 0.25, vibrato: true, cola: true });
  });
  aplicarEco(b, 0.23, 0.35);
  guardarWav('Efectos', 'Eclipse', b, 0.6);

  b = crearBuffer(1.8);
  [69, 72, 74, 76, 79, 81].forEach(function (nota, i) {
    sumarCuerda(b, i * 0.1, frecuenciaDeNota(nota), 1.2, 0.6, azar);
  });
  [69, 76, 81].forEach(function (nota) {
    sumarTono(b, 0.6, 1.2, { forma: 'flauta', frecuencia: frecuenciaDeNota(nota), ataque: 0.05, caida: 0.6, volumen: 0.25, cola: true });
  });
  guardarWav('Efectos', 'Victoria', b, 0.6);

  b = crearBuffer(1.0);
  [84, 88, 91, 96].forEach(function (nota, i) {
    sumarTono(b, i * 0.06, 0.8, { forma: 'seno', frecuencia: frecuenciaDeNota(nota), caida: 0.3, volumen: 0.35, cola: true });
  });
  aplicarEco(b, 0.12, 0.3);
  guardarWav('Efectos', 'Logro', b, 0.55);

  // Cinco notas de charango, de grave a agudo: rojo, naranja, amarillo, verde, celeste.
  [69, 72, 74, 76, 79].forEach(function (nota, i) {
    b = crearBuffer(1.1);
    sumarCuerda(b, 0, frecuenciaDeNota(nota), 1.1, 0.8, azar);
    sumarCuerda(b, 0.005, frecuenciaDeNota(nota + 12), 1.1, 0.3, azar);
    guardarWav('Efectos', 'Nota' + i, b, 0.6);
  });

  b = crearBuffer(0.4);
  sumarTono(b, 0, 0.4, { forma: 'sierra', frecuencia: 150, caida: 0.2, volumen: 0.35, cola: true });
  sumarTono(b, 0, 0.4, { forma: 'sierra', frecuencia: 159, caida: 0.2, volumen: 0.35, cola: true });
  guardarWav('Efectos', 'NotaEquivocada', b, 0.5);

  b = crearBuffer(0.45);
  sumarRuido(b, 0, 0.45, 0.7, 0.2, 0.04, azar);
  guardarWav('Efectos', 'Temblor', b, 0.45);

  b = crearBuffer(0.3);
  sumarRuido(b, 0, 0.2, 0.8, 0.05, 0.25, azar);
  sumarTono(b, 0, 0.3, { forma: 'seno', frecuencia: 110, frecuenciaFinal: 45, caida: 0.1, volumen: 0.9, cola: true });
  guardarWav('Efectos', 'Golpe', b, 0.6);

  b = crearBuffer(0.3);
  sumarTono(b, 0, 0.08, { forma: 'cuadrada', frecuencia: 520, caida: 0.04, volumen: 0.4 });
  sumarTono(b, 0.08, 0.22, { forma: 'cuadrada', frecuencia: 330, frecuenciaFinal: 660, caida: 0.1, volumen: 0.35, cola: true });
  guardarWav('Efectos', 'BloqueSorpresa', b, 0.5);

  b = crearBuffer(0.6);
  for (let i = 0; i < 6; i++) {
    const frecuencia = 500 + azar() * 600;
    sumarTono(b, i * 0.08, 0.07, { forma: 'seno', frecuencia: frecuencia, frecuenciaFinal: frecuencia * 1.8, caida: 0.03, volumen: 0.4, cola: true });
  }
  guardarWav('Efectos', 'Burbujas', b, 0.45);

  b = crearBuffer(0.4);
  sumarRuido(b, 0, 0.4, 0.8, 0.12, 0.5, azar);
  sumarTono(b, 0, 0.15, { forma: 'seno', frecuencia: 300, frecuenciaFinal: 900, caida: 0.05, volumen: 0.3, cola: true });
  guardarWav('Efectos', 'Chapuzon', b, 0.5);

  b = crearBuffer(0.6);
  sumarRuido(b, 0, 0.6, 1.0, 0.15, 0.9, azar);
  sumarTono(b, 0, 0.25, { forma: 'sierra', frecuencia: 1200, frecuenciaFinal: 200, caida: 0.1, volumen: 0.3, cola: true });
  guardarWav('Efectos', 'Rayo', b, 0.55);

  // "Wah wah wah": la trampa se ríe de ti.
  b = crearBuffer(1.1);
  [[62, 0], [61, 0.25], [60, 0.5], [59, 0.75]].forEach(function (par) {
    const largo = par[1] === 0.75 ? 0.35 : 0.24;
    sumarTono(b, par[1], largo, { forma: 'sierra', frecuencia: frecuenciaDeNota(par[0] - 12), ataque: 0.03, caida: 0.2, volumen: 0.4, vibrato: true, cola: true });
  });
  guardarWav('Efectos', 'Trampa', b, 0.5);

  b = crearBuffer(0.05);
  sumarTono(b, 0, 0.05, { forma: 'triangular', frecuencia: 1500, caida: 0.012, volumen: 0.4, cola: true });
  guardarWav('Efectos', 'Clic', b, 0.4);
}

// ---------- Música ----------
// Escala pentatónica menor andina (La, Do, Re, Mi, Sol) en varias octavas.
const pentatonica = [57, 60, 62, 64, 67, 69, 72, 74, 76, 79, 81];

// Una melodía de 8 compases con frases que se repiten (así suena a canción).
function crearMelodia(azar, cantidadCompases) {
  const motivo = [];
  let posicion = 5;
  for (let i = 0; i < 8; i++) {
    posicion = Math.max(2, Math.min(pentatonica.length - 1, posicion + Math.round((azar() - 0.5) * 3)));
    motivo.push(posicion);
  }
  const melodia = [];
  for (let compas = 0; compas < cantidadCompases; compas++) {
    for (let i = 0; i < 8; i++) {
      let nota = motivo[i];
      // La segunda mitad varía un poco y la frase final baja a la tónica.
      if (compas % 2 === 1 && i >= 4) {
        nota = Math.max(0, nota - 1 - Math.floor(azar() * 2));
      }
      if (compas === cantidadCompases - 1 && i >= 6) {
        nota = 5;
      }
      melodia.push(azar() < 0.18 ? -1 : pentatonica[nota]);
    }
  }
  return melodia;
}

function crearCancion(nombre, ajustes) {
  const azar = crearAzar(ajustes.semilla);
  const segundosPorCorchea = 60 / ajustes.pulsos / 2;
  const compases = 8;
  const duracion = compases * 8 * segundosPorCorchea;
  const b = crearBuffer(duracion + 0.01);
  const melodia = crearMelodia(azar, compases);
  // Bajo: La - Fa - Do - Sol (en la pentatónica: La, Do, Sol, Mi).
  const bajos = [45, 48, 43, 40];

  for (let compas = 0; compas < compases; compas++) {
    const inicioCompas = compas * 8 * segundosPorCorchea;
    const bajo = bajos[compas % bajos.length] + ajustes.transporte;

    if (ajustes.colchon) {
      [0, 7, 12].forEach(function (intervalo) {
        sumarTono(b, inicioCompas, 8 * segundosPorCorchea, { forma: 'seno', frecuencia: frecuenciaDeNota(bajo + 12 + intervalo), ataque: 0.4, caida: 2.5, volumen: 0.12, cola: true });
      });
    }
    if (ajustes.bajoPulsado) {
      for (let i = 0; i < 8; i += 2) {
        sumarCuerda(b, inicioCompas + i * segundosPorCorchea, frecuenciaDeNota(bajo + (i === 4 ? 7 : 0)), 2 * segundosPorCorchea, 0.45, azar);
      }
    } else {
      sumarTono(b, inicioCompas, 8 * segundosPorCorchea, { forma: 'triangular', frecuencia: frecuenciaDeNota(bajo), ataque: 0.02, caida: 1.5, volumen: 0.3, cola: true });
    }
    if (ajustes.rasgueo) {
      // Rasgueo de huayño: largo-corto-corto.
      [0, 3, 4, 6].forEach(function (corchea) {
        [0, 3, 7, 12].forEach(function (intervalo, cuerda) {
          sumarCuerda(b, inicioCompas + corchea * segundosPorCorchea + cuerda * 0.012, frecuenciaDeNota(bajo + 24 + intervalo), 0.6, 0.18, azar);
        });
      });
    }
    if (ajustes.bombo) {
      [0, 3, 4].forEach(function (corchea) {
        const t = inicioCompas + corchea * segundosPorCorchea;
        sumarTono(b, t, 0.25, { forma: 'seno', frecuencia: 95, frecuenciaFinal: 45, caida: 0.08, volumen: 0.6, cola: true });
      });
    }
    if (ajustes.maraca) {
      for (let i = 0; i < 8; i++) {
        sumarRuido(b, inicioCompas + i * segundosPorCorchea, 0.06, i % 2 === 0 ? 0.12 : 0.07, 0.02, 0.9, azar);
      }
    }
    for (let i = 0; i < 8; i++) {
      const nota = melodia[compas * 8 + i];
      if (nota < 0) {
        continue;
      }
      const t = inicioCompas + i * segundosPorCorchea;
      const notaFinal = nota + ajustes.transporte + ajustes.octavaMelodia;
      if (ajustes.instrumento === 'cuerda') {
        sumarCuerda(b, t, frecuenciaDeNota(notaFinal), 3 * segundosPorCorchea, 0.5, azar);
      } else if (ajustes.instrumento === 'marimba') {
        sumarTono(b, t, 2 * segundosPorCorchea, { forma: 'seno', frecuencia: frecuenciaDeNota(notaFinal), caida: 0.12, volumen: 0.4, cola: true });
        sumarTono(b, t, 2 * segundosPorCorchea, { forma: 'seno', frecuencia: frecuenciaDeNota(notaFinal) * 4, caida: 0.03, volumen: 0.1, cola: true });
      } else {
        sumarTono(b, t, 1.6 * segundosPorCorchea, { forma: 'flauta', frecuencia: frecuenciaDeNota(notaFinal), ataque: 0.04, caida: 0.5, volumen: 0.22, vibrato: true, cola: true });
      }
    }
  }
  if (ajustes.eco) {
    aplicarEco(b, segundosPorCorchea * 1.5, ajustes.eco);
  }
  guardarWav('Musica', nombre, b, 0.45);
}

// Estilo elegido por Mayerli: HUAYÑO ALEGRE (muestra "A" de opciones_musica.js).
// Quena con la melodía, charango rasgueado (largo-corto-corto), bajo pulsado y
// bombo. Cada mundo tiene su propia melodía, tono y velocidad.
const melodiasHuayno = [
  [76, 76, 74, 72, 74, 72, 69, null, 72, 74, 76, 79, 76, 74, 72, null, 76, 76, 74, 72, 74, 72, 69, 67, 69, 72, 69, 67, 69, null, 69, null],
  [69, 72, 74, 76, 74, 72, 74, null, 76, 79, 76, 74, 72, 69, 72, null, 69, 72, 74, 76, 79, 81, 79, 76, 74, 72, 74, 72, 69, null, 69, null],
  [81, 79, 76, 79, 76, 74, 72, null, 74, 76, 74, 72, 69, 72, 74, null, 81, 79, 76, 74, 76, 74, 72, 69, 67, 69, 72, 69, 69, null, 69, null],
  [72, null, 72, 74, 76, 74, 72, 69, 72, null, 72, 74, 76, 79, 76, null, 79, 81, 79, 76, 74, 76, 74, 72, 69, 72, 74, 72, 69, null, 69, null]
];

function crearHuayno(nombre, numeroMelodia, pulsos, transporte, semilla, conColchon) {
  const azar = crearAzar(semilla);
  const paso = 60 / pulsos / 2;
  const melodia = melodiasHuayno[numeroMelodia];
  const total = melodia.length * 2;
  const b = crearBuffer(total * paso + 0.01);
  const acordes = [45, 48, 43, 45];
  for (let i = 0; i < total; i++) {
    const nota = melodia[i % melodia.length];
    if (nota === null) { continue; }
    sumarTono(b, i * paso, paso * 1.8, { forma: 'flauta', frecuencia: frecuenciaDeNota(nota + transporte), ataque: 0.03, caida: 0.6, volumen: 0.3, vibrato: true, cola: true });
  }
  for (let compas = 0; compas < total / 8; compas++) {
    const raizNota = acordes[compas % 4] + transporte;
    const t0 = compas * 8 * paso;
    // Rasgueo de charango del huayño: largo-corto-corto.
    [0, 3, 4, 6].forEach(function (corchea) {
      [12, 19, 24, 27].forEach(function (intervalo, cuerda) {
        sumarCuerda(b, t0 + corchea * paso + cuerda * 0.012, frecuenciaDeNota(raizNota + intervalo), 0.5, 0.16, azar);
      });
    });
    [0, 3, 4].forEach(function (corchea) {
      sumarTono(b, t0 + corchea * paso, 0.25, { forma: 'seno', frecuencia: 100, frecuenciaFinal: 45, caida: 0.08, volumen: 0.7, cola: true });
    });
    sumarCuerda(b, t0, frecuenciaDeNota(raizNota), paso * 3, 0.44, azar);
    sumarCuerda(b, t0 + 4 * paso, frecuenciaDeNota(raizNota + 7), paso * 3, 0.44, azar);
    if (conColchon) {
      [12, 19, 24].forEach(function (intervalo) {
        sumarTono(b, t0, 8 * paso, { forma: 'seno', frecuencia: frecuenciaDeNota(raizNota + intervalo), ataque: 0.3, caida: 2, volumen: 0.1, cola: true });
      });
    }
  }
  aplicarEco(b, paso * 1.5, 0.15);
  guardarWav('Musica', nombre, b, 0.45);
}

function crearMusica() {
  crearHuayno('MusicaMenu', 0, 112, 0, 11, true);
  crearHuayno('MusicaMundo1', 0, 124, 0, 21, false);
  crearHuayno('MusicaMundo2', 1, 116, -2, 32, true);
  crearHuayno('MusicaMundo3', 2, 120, 2, 43, false);
  crearHuayno('MusicaMundo4', 3, 132, 3, 54, false);
  crearHuayno('MusicaMundo5', 1, 128, 0, 65, false);
  crearHuayno('MusicaMundo6', 2, 136, -3, 76, true);
}

// Las funciones se comparten con opciones_musica.js (las muestras para elegir).
module.exports = { crearAzar, crearBuffer, frecuenciaDeNota, sumarTono, sumarRuido, sumarCuerda, aplicarEco, frecuenciaMuestreo };

// Solo se crean los archivos si se corre este programa directamente.
if (require.main === module) {
  console.log('Creando efectos...');
  crearEfectos();
  console.log('Creando música...');
  crearMusica();
  console.log('Listo.');
}
