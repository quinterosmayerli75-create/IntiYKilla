# Checklist – Inti y Killa

Marca cada tarea con [x] al terminarla. Orden según el cronograma del GDD. Plazo: 15 de diciembre de 2026.

## Semana 1: base (28 oct – 3 nov)
- [x] Instalar Unity 6 LTS con el módulo WebGL
- [x] Instalar VS Code y la extensión Claude Code
- [ ] Instalar el plugin oficial de Unity para Claude Code
- [x] Crear el proyecto con la plantilla Universal 2D
- [x] Instalar los paquetes del GDD (sección 9)
- [x] Crear el repositorio en GitHub con .gitignore de Unity
- [x] Agregar GDD.md, CHECKLIST.md y CLAUDE.md al repositorio
- [x] Crear la estructura de carpetas
- [x] Configurar el Input System para 2 jugadores
- [x] Programar movimiento y salto de Inti y Killa
- [x] Programar charcos de lava, agua y veneno
- [x] Programar muerte y reinicio del nivel
- [x] Programar gemas y puertas de salida
- [x] Configurar la cámara Cinemachine para los dos
- [ ] Crear tileset base, paleta y Rule Tiles (bloques de sal listos; faltan los demás mundos)
- [x] Armar los niveles 1-1, 1-2 y 1-3

## Semana 2: estructura de mundos y Mundo 1 (4 – 10 nov)
- [x] Cambiar a 6 mundos con 5 niveles cada uno (DatosJuego y GestorProgreso)
- [x] Pantallas SeleccionMundo y SeleccionNivel
- [x] Mensaje "¡Mundo completado!" al ganar el nivel 5
- [x] Botones y palancas
- [x] Altar de eclipse (intercambio de poderes)
- [x] Luces 2D e iluminación de Inti
- [x] Armar los niveles 1-4 y 1-5 (Salar de Uyuni)
- [x] Trampas engañosas: suelo falso, bloque invisible, púas ocultas, techo que cae, gema trampa, puerta falsa, plataforma que huye, botón engañoso y enemigo sorpresa
- [x] Trampas de traición: botón de traición, palanca sospechosa y placa vinculada
- [x] Sistema de muertes: reinicio rápido, contador, récord y mensajes graciosos
- [x] Estrellas por pocas muertes (máximo configurable por nivel)
- [x] Poner trampas en los niveles 1-1 a 1-5 y 2-1
- [x] RemolinoViento y remolinos de sal en los niveles 1-4 y 1-5
- [x] Mundo 1 completo según la plantilla del GDD
- [x] Aturdir enemigos al saltar encima (3 segundos)
- [x] PeligroQueCae y EnemigoVolador (Mundo 2)
- [x] EnemigoEnPicada y PiedraRodante (Mundo 3)
- [x] EnemigoPatrulla y LanzadorProyectiles (Mundo 4)
- [x] EnemigoPerseguidor (Mundo 5)
- [x] Jefe final GuardianEclipse (nivel 6-5)
- [x] Vagonetas y plataformas móviles
- [x] Cajas empujables
- [x] Los jugadores se atraviesan, aura del color del elemento y efecto visual del eclipse
- [x] Rocas que caen más rápido y texto de ayuda legible
- [x] Niebla y lluvia
- [x] Habilidades: Killa congela charcos e Inti derrite el hielo (AguaCongelable)
- [x] Sistema de día y noche

## Semana 3: Mundo 2 (11 – 17 nov)
- [x] Armar los niveles 2-1 a 2-5 con más trampas (Minas de Potosí)
- [x] Lianas, hojas trampolín y monos
- [x] Cuerdas de charango y puerta melódica
- [x] Eclipse automático (con un instante de gracia en los charcos al cambiar)

## Semana 4: Mundos 3 y 4 (18 – 24 nov)
- [x] Armar los niveles 3-1 a 3-5 con más trampas (Yungas; traición en 3-4 y 3-5)
- [x] Armar los niveles 4-1 a 4-5 con más trampas (Trópico; traición en 4-4 y 4-5)
- [x] Crecida del río en el nivel 4-4

## Versión difícil (pedido del revisor, 9 nov)
- [x] Trampas nuevas: PisoQueSeCalienta, PuertasQueSeCambian, GemaQueHuye, PlataformaQueSeVoltea, ZonaControlesInvertidos y flecha engañosa
- [x] Monos y llamas solo apuntan a quien está a su altura (el mono del 4-2 mataba desde la copa)
- [x] Más trampas en los 30 niveles, con dificultad progresiva fuerte
- [x] Jugar los 30 niveles en la versión difícil y confirmar que todos se pueden ganar (prueba automática: 30 de 30 ganados seguidos, sin muertes)
- [x] Trampas del desafío en los niveles: lluvia de rocas con sombras (1-3, 2-1, 3-1, 6-1), poción engañosa (1-2), piso que arrastra (2-2), bicho o mono que cae del techo (1-5, 2-3, 3-2, 4-4) y bloque que baja a aplastar (2-4)
- [x] Menos trampas repetidas: el cambio de puertas queda solo en los finales de mundo (2-5, 3-5, 5-5, 6-5) y hay menos pisos que se calientan
- [x] Quitar trampas imposibles de superar: púas del 3-2 y del 3-5, enemigo de la salida del 5-2 y veneno del centro del 6-1
- [x] Colocar en los niveles el suelo que desaparece al saltar (salida del 1-2) y el sensor con el bloque que cierra el regreso (1-1); probados por separado y con los 30 niveles otra vez ganados seguidos
- [x] Animar la lava y el agua (que fluyan como un río)
- [ ] Plataformas de roca flotante y decoración como en las imágenes de referencia (imágenes de Leonardo AI, ver PROPUESTA_TRAMPAS.md)
- [x] Arte con IA (20 nov): puerta de fuego y de agua, franjas de lava, agua y veneno, y un bloque por mundo (mina, Yungas, Trópico, Aiquile, Isla del Sol) en las plataformas. Originales en `ArteOriginal/Gemini`
- [ ] Volver a generar el bloque de Aiquile sin la palabra "AIQUILE" escrita

## Versión engañosa (ver PROPUESTA_TRAMPAS.md, aprobada el 11 nov)
- [x] Pruebas del punto de partida: 30 de 30 niveles cargan, el bot gana los 30, sistema y piezas del desafío sin fallos
- [x] Etapa 0: bot de pruebas guardado en el proyecto (`01_Scripts/HerramientasDePrueba`, menú "Inti y Killa > Pruebas" y `Herramientas/correr_bot.ps1`); probado desde el proyecto
- [x] Prueba de reinicio: en los 30 niveles se disparan las trampas, muere Inti y todo vuelve a su estado inicial (150 de 150 comprobaciones)
- [ ] Confirmar que se alcanzan las gemas que el bot no recoge (3-1, 4-1, 4-4, 4-5, 5-2, 5-3, 5-4, 5-5, 6-3); se hace al actualizar las rutas de cada mundo
- [ ] Etapa 1: piezas nuevas (gema explosiva, gema que persigue, plataforma fantasma, palanca engañosa, roca por detrás, nube tramposa, salida que se aleja, sensor al llegar a la salida)
- [ ] Etapa 2: Mundos 1 y 2 (6 y 7 trampas por nivel, con momentos memorables)
- [ ] Etapa 3: Mundos 3 y 4 (8 y 9 trampas por nivel)
- [ ] Etapa 4: Mundos 5 y 6 (10 y 11-12 trampas por nivel)
- [ ] Bot sobre los 30 niveles y partida de prueba después de cada etapa

## Versión psicológica (pedido del 20 nov: ideas de los videos)
- [x] Sala que se repite (bucle de 3 vueltas, cada vuelta cambia una regla) en 2-3, 3-2, 4-2, 5-1 y 6-4
- [x] Trampas nuevas colocadas: nube con rayo (1-5, 3-1), gema imán (2-1, 6-1), antorcha que dispara (2-2), arbusto con dientes (4-1), trampolín catapulta (4-2), cartel que cae (4-4), arena movediza (5-3), poción de peso (5-4), púas de goma y púas que caen del techo (6-3)
- [x] Los proyectiles ya no dañan a quien espera adentro de su puerta (regla de justicia)
- [x] Prueba automática: piezas psicológicas 0 fallos, piezas del desafío 0 fallos, 30 de 30 niveles ganados por el bot
- [ ] Colocar en algún nivel el enemigo escalera y la roca gigante que rueda (ya programados)
- [ ] Partida de prueba con personas (Mayerli y el ingeniero)

## Ajustes tras la partida de Mayerli (22 nov)
- [x] Lo que cae va más rápido: bloques del techo (aviso de 0,4 s y caída a 45), rocas de la mina, lluvia de rocas, púas y bichos que caen
- [x] Guardián del 6-5 más rápido (dispara cada 1,4 s y sus bolas vuelan más rápido)
- [x] Pantalla negra con "Intento N" al morir, para que se note el reinicio
- [x] Gemas con forma de estrella (dibujo propio, teñido por elemento)
- [x] Luces de la melodía con colores vivos (las notas que faltan, más chicas)
- [x] Monos con más alcance hacia abajo y más seguidos
- [x] Historia nueva: los hermanos perdidos que vuelven a casa (Intro, Final y GDD)
- [x] Tiempo límite de 1 minuto en 6-4 y 6-5; si pierden en el 6-5, vuelven al 6-1
- [x] Más trampas en los Mundos 5 y 6 (nubes, arbustos, gemas imán, púas de goma) y atajo que se rompe en el 4-1
- [x] Prueba automática: sistema, piezas, desafío y reinicio sin fallos; 30 de 30 niveles ganados
- [ ] Dibujos para lo que sigue geométrico (prompts entregados: botón, palanca, altar, compuerta, cristales, mono, serpiente, murciélago, remolino, nube, hoja, cristal de luz, caja, vagoneta, roca, Guardián, arbusto)
- [ ] Más plataformas que se mueven o desaparecen en los niveles

## Ajustes del 23 nov
- [x] 3 vidas por nivel, visibles en pantalla; al perder las 3, el nivel empieza de cero (y la sala que se repite vuelve a la vuelta 1). En el 6-5, al perder las 3 vidas se vuelve al 6-1
- [x] La historia de los hermanos aparece al apretar "Jugar" (antes solo en el juego exportado)
- [x] Aviso claro al entrar a la neblina ("izquierda y derecha al revés") y neblina más visible
- [x] Rocas y piedras más rápidas (lluvia de rocas, rocas de la mina, piedras que ruedan)
- [x] Bloques dibujados del mundo también en el suelo, muros, compuertas, bloques de día y noche y plataformas que se rompen
- [x] Más trampas en los Mundos 1 y 2 (nube en el 1-1, gemas imán en 1-3, 1-4 y 2-2)
- [x] Guía para pasar cada nivel: `GUIA_DE_NIVELES.md`
- [x] Prueba automática: sistema, piezas, desafío y reinicio sin fallos; 30 de 30 niveles ganados

## Ajustes del 24 nov (trampas al estilo "Gato Bros")
- [x] Trampa nueva: bicho que salta de los charcos (`CriaturaQueSalta`), con burbujas de aviso
- [x] Trampa nueva: bloque "?" que suelta un bichito al golpearlo de cabeza (`BloqueSorpresa`)
- [x] Mundos 1 y 2 más difíciles: bichos en los charcos de 1-1 a 1-5, 2-1, 2-4 y 2-5; bloques "?" en 1-1, 2-2 y 2-3
- [x] Mundo 5 con más estructura: repisas, balcones que se rompen, gemas nuevas y bloques "?"; peces que saltan hasta las lomas en el 5-1
- [x] Guía de niveles: explicación más clara del 5-2 (puerta melódica) y del 6-2 (escalinatas)

## Ajustes del 25 nov
- [x] Logros (`GestorLogros`): nivel perfecto = pasarlo con las 3 vidas intactas; logros por el primero, por cada mundo perfecto y por los 30 niveles
- [x] Botón "Logros" en el menú principal (`PantallaLogros`) y aviso de logro nuevo en la ventana de victoria
- [x] El bloque invisible se vuelve a esconder a los 3 segundos (ya no deja a nadie atascado, como pasaba en el 2-1)
- [x] Farol junto al botón derecho del 2-2 (no se veía en la oscuridad)
- [x] Guía: cómo pasar el 2-1, 2-2 y 2-4
- [x] Al perder las 3 vidas en los niveles 2 a 5 de un mundo, se vuelve al nivel 1 de ese mundo
- [x] Bloque del techo más rápido (cae a 60) y tiembla antes de caer; el que suelta un botón o una gema cae a los 0,3 s

## Ajustes del 4 dic (juego más amable y mejor presentado)
- [x] Dos toques para perder una vida (2 corazones por personaje, parpadeo sin daño); cada 3 gemas se recupera un corazón y todas las gemas dan una vida extra
- [x] Sin vidas se repite el mismo nivel (se quitó volver al nivel 1 del mundo y al 6-1)
- [x] Menos trampas sorpresa: ninguna en los mundos 1 y 2, pocas del 3 al 6; la sala que se repite solo queda en el 6-4
- [x] Globos de diálogo (`TutorialDelNivel`, `GloboDeDialogo`) que explican cada mecánica nueva en 23 niveles
- [x] Tipografías Lilita One y Varela Round (Google Fonts, licencia OFL, en `UI/Fuentes`) y `EstiloVisual` para toda la interfaz
- [x] HUD nuevo: panel del nivel con gemas y vidas, y tarjetas de Inti y Killa con sus corazones
- [x] Pantalla de inicio animada (`AnimacionMenu`): título que flota, sol y luna del eclipse, chispas y personajes grandes
- [x] Neblina morada de bordes suaves y humo del veneno más chico
- [x] Globos de diálogo más largos (Enter: seguir, H: repetir); 3-1 sin neblina morada en el primer salto y niebla más liviana
- [x] Historia del inicio y del final como cuento ilustrado (`IlustracionHistoria`): paisajes, eclipse y los hermanos animados

## Ajustes del 8 dic
- [x] Cuerdas del Mundo 5 más visibles: haz de luz e insignia ♪ de su color, y "DE DÍA"/"DE NOCHE"
- [x] Jefe final más difícil: dispara más seguido y lanza ráfagas de bombas; cada golpe cura a los jugadores
- [x] Subida a las puertas con escalones flotantes en 2-1, 2-2, 2-3, 2-4 y 4-1
- [x] Vuelven trampas justas (con aviso) en 1-5, 2-1 a 2-5, 3-1, 3-2, 4-1, 4-4, 5-2, 5-5 y 6-1
- [x] Trampas sorpresa en niveles alternados (3-1, 3-3, 3-5, 4-2, 4-4, 5-1, 5-3, 5-5, 6-2, 6-4) y en el 2-5
- [x] 4-1 con ruta alta opcional de ramas flotantes; paneles del HUD transparentes si tapan puertas o personajes

## Ajustes del 10 dic (primera calificación de una compañera: 7/10)
- [x] Formulario de Google para calificar el juego (`Herramientas/crear_formulario_google.gs`)
- [x] Inti y Killa animados: piernas al caminar, respiración, salto, aterrizaje, golpe y polvo (`AnimacionPersonaje`, `PolvoDelPiso`; piezas recortadas con `Herramientas/separar_piernas.js`)
- [x] Arte más nítido: las imágenes se achican con mipmaps
- [x] 1-1 en equipo: la palanca de cada uno abre la reja del compañero
- [x] Dibujos para compuertas y palancas (`Herramientas/dibujar_reja.js`)
- [x] Corregido: en el 1-1 se podían trabar en la unión del piso de arriba

- [x] Enemigos con dibujo propio y animados (`AnimacionEnemigo`, `Herramientas/dibujar_enemigos.js`): murciélago, cóndor, llama, mono, serpiente, avispa, araña, peces de los charcos, diablillo de la Diablada, Guardián del Eclipse, arbusto, nube y rocas
- [x] Corregido: el arbusto del 4-1 flotaba al lado de la plataforma

## Ajustes del 11 dic
- [x] Las puertas de salida se abren cuando llega su dueño, que entra y espera adentro; al ganar caminan al fondo y se cierran (`PuertaAnimada`, `Herramientas/separar_puertas.js`)
- [x] La ventana de victoria espera a que terminen de entrar
- [x] Puerta de fuego con dibujo propio (`Herramientas/dibujar_puerta_fuego.js`): la anterior tenía marca de agua de un banco de imágenes

## Semana 5: Mundos 5 y 6 e interfaz (25 nov – 1 dic)
- [x] Armar los niveles 5-1 a 5-5 con más trampas (Aiquile; traición en 5-4 y 5-5)
- [x] Armar los niveles 6-1 a 6-5 (Isla del Sol; traición en 6-4; jefe en 6-5)
- [x] Menú principal
- [x] Selección de mundo con tarjetas y selección de nivel con cuadros (arte provisional)
- [x] Arte de los 6 mundos (tarjetas y fondos en `03_Sprites/Interfaz`; originales en ArteOriginal/Mundos)
- [ ] HUD definitivo con gemas y muertes (versión temporal lista)
- [x] Pausa (Esc), opciones (volumen y pantalla completa), ventana de victoria y reinicio al morir
- [x] Sistema de estrellas
- [x] Guardado con PlayerPrefs

## Semana 6: arte y sonido (2 – 8 dic)
- [x] Animaciones finales de los personajes
- [ ] Fondos con parallax de los 6 mundos
- [x] Música por mundo y efectos de sonido (sintetizados con `Herramientas/generar_sonidos.js`: 24 efectos, 5 notas de charango y 7 canciones en estilo huayño, elegido entre 5 muestras; `GestorSonido`)
- [x] Charcos que se distinguen de lejos: llamitas y chispas en la lava, gotitas en el agua y humo verde en el veneno (`EfectoEncimaDelLiquido`)
- [x] Volúmenes separados de música y efectos (en Opciones de la pausa; se hizo por código en vez de Audio Mixer)
- [ ] Partículas, temblor de cámara y bloom
- [x] Intro y escena final (historia en páginas; textos provisionales)
- [ ] Traducción al inglés

## Semana 7: pruebas y publicación (9 – 15 dic)
- [ ] Poner `modoPruebaTodoAbierto` en false en GestorProgreso (ahora todo está desbloqueado para probar)
- [ ] Pruebas con al menos 3 parejas de jugadores y corrección de errores
- [x] Build para Windows (.exe) con el menú "Inti y Killa > Crear .exe para Windows" (`ConstructorDelJuego`)
- [ ] Build WebGL optimizada
- [ ] Página en itch.io con capturas, descripción y créditos
- [ ] Preparar la presentación para la defensa
