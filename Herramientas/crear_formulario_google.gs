// =====================================================================
// crear_formulario_google.gs
// Proyecto: Inti y Killa
// Descripción: Crea un Google Forms con las preguntas para calificar el
//              juego, y una hoja de cálculo donde se guardan las respuestas.
// Uso: pegarlo en https://script.google.com (proyecto nuevo) y apretar
//      "Ejecutar". Al terminar, los links salen abajo, en "Registro de
//      ejecución". Nadie necesita cuenta de Claude para responder.
// =====================================================================

function crearFormulario() {
  var formulario = FormApp.create('¿Qué te pareció Inti y Killa?');
  formulario.setDescription('Gracias por jugar. Tu opinión ayuda a mejorar el juego antes de publicarlo. Son 2 minutos.');
  formulario.setConfirmationMessage('¡Gracias por jugar! Tu opinión ya llegó. Inti y Killa te lo agradecen.');
  formulario.setAllowResponseEdits(true);
  formulario.setProgressBar(true);

  formulario.addTextItem().setTitle('Tu nombre (opcional)');

  formulario.addListItem()
    .setTitle('¿Hasta qué mundo llegaste?')
    .setChoiceValues([
      'Mundo 1 · Salar de Uyuni',
      'Mundo 2 · Minas de Potosí',
      'Mundo 3 · Yungas',
      'Mundo 4 · Trópico',
      'Mundo 5 · Aiquile',
      'Mundo 6 · Isla del Sol (¡lo terminé!)'
    ])
    .setRequired(true);

  formulario.addSectionHeaderItem()
    .setTitle('Califica del 1 al 5')
    .setHelpText('1 = muy mal, 5 = excelente');

  var temas = [
    ['Diversión', '¿Te divertiste jugando?'],
    ['Juego en equipo', '¿Necesitaron ayudarse entre los dos?'],
    ['Dibujos y colores', 'Personajes, fondos y efectos'],
    ['Animación de los personajes', '¿Se mueven bien al caminar y saltar?'],
    ['Música y sonidos', 'El huayño, los efectos, el charango'],
    ['Controles', '¿Fue fácil moverse y saltar?'],
    ['Trampas', '¿Fueron justas y divertidas?'],
    ['Historia', 'Los hermanos perdidos y el eclipse'],
    ['Explicaciones', 'Los globos de diálogo']
  ];
  temas.forEach(function (tema) {
    formulario.addScaleItem()
      .setTitle(tema[0])
      .setHelpText(tema[1])
      .setBounds(1, 5)
      .setLabels('Muy mal', 'Excelente')
      .setRequired(true);
  });

  formulario.addMultipleChoiceItem()
    .setTitle('¿Cómo te pareció la dificultad?')
    .setChoiceValues(['Muy fácil', 'Fácil', 'Justa', 'Difícil', 'Muy difícil'])
    .setRequired(true);

  formulario.addTextItem().setTitle('¿Qué nivel te costó más? (por ejemplo 3-4)');
  formulario.addTextItem().setTitle('¿Cuál fue tu nivel favorito?');
  formulario.addParagraphTextItem().setTitle('¿Qué fue lo que más te gustó?');
  formulario.addParagraphTextItem().setTitle('¿Qué cambiarías o mejorarías?');
  formulario.addParagraphTextItem().setTitle('¿Encontraste algún error? ¿Dónde?');

  formulario.addMultipleChoiceItem()
    .setTitle('¿Se lo recomendarías a un amigo?')
    .setChoiceValues(['Sí', 'Tal vez', 'No'])
    .setRequired(true);

  formulario.addScaleItem()
    .setTitle('Nota final')
    .setHelpText('Del 1 al 10, ¿qué nota le das al juego?')
    .setBounds(1, 10)
    .setLabels('Muy mal', '¡Excelente!')
    .setRequired(true);

  // Que quede publicado y que cualquiera con el link pueda responder. (Según el
  // tipo de cuenta de Google, alguna de estas opciones puede no existir.)
  try { formulario.setPublished(true); } catch (error) { Logger.log('Publicar: ' + error.message); }
  try { formulario.setRequireLogin(false); } catch (error) { /* cuenta personal: no hace falta */ }

  // Las respuestas se guardan también en una hoja de cálculo.
  var hoja = SpreadsheetApp.create('Respuestas · Inti y Killa');
  formulario.setDestination(FormApp.DestinationType.SPREADSHEET, hoja.getId());

  Logger.log('LINK PARA TUS COMPAÑEROS: ' + formulario.getPublishedUrl());
  Logger.log('PARA EDITARLO TÚ: ' + formulario.getEditUrl());
  Logger.log('RESPUESTAS: ' + hoja.getUrl());
}
