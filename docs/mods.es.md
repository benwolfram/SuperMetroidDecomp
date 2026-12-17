# Mods

[English](mods.md) · **Español**

Un mod cambia lo que el juego muestra, reproduce o usa: sus imágenes, su música, sus sonidos, sus textos, sus filtros o
los valores de los que está hecho su juego. Los mods se buscan, se instalan, se activan y desactivan, se
actualizan y se desinstalan en la página **MODS** de la pantalla de título. Se guardan en los datos propios del juego,
así que una actualización del juego, y los recursos creados de nuevo a partir de tu ROM, los dejan tal como están.

## La página MODS

En la pantalla de título, elige **MODS**. La página lee lo que ofrecen los repositorios al abrirse. Sus filas,
**INSTALLED**, **BROWSE** y **REPOSITORIES**, muestran a la derecha cuántos tienen, e INSTALLED muestra ↑ y cuántas
mientras esperan actualizaciones. Bajo una línea, la página dice lo que tiene la fila elegida. **A OPEN** abre una
fila y **SEL IMPORT** importa un archivo (más abajo).

Las páginas bajo MODS están en el marco de opciones de la pantalla de pausa. Arriba está la ruta desde MODS, como
MODS > INSTALLED; si es demasiado larga pierde su principio, no su final. La página de un mod tiene el nombre del mod
en grande bajo la ruta. La fila elegida está sobre una banda, con su valor a la derecha, y bajo una línea la página
dice lo que hace esa fila. En una pantalla ancha, la primera imagen de un mod y su versión, autor y actualización
están a la derecha de las filas, en INSTALLED y BROWSE para el mod bajo el cursor; en una estrecha están bajo el
nombre en la página del propio mod. Ninguna página tiene una fila BACK: **B BACK** en la esquina vuelve atrás.

- **INSTALLED** lista los mods que has instalado, de la A a la Z, cada uno con su versión y **ON** u **OFF**. Si se
  ofrece una versión más nueva, ↑ y esa versión ocupan el lugar de la versión, iluminadas. **X SWITCH** activa o
  desactiva el mod bajo el cursor, y **SEL IMPORT** importa un archivo, como en MODS. Si dos mods cambian lo mismo,
  gana el que se instaló primero. Elige uno para ver su página:
  - **SWITCHED ON** lo activa o lo desactiva.
  - Cada una de sus opciones, si tiene, con el nombre que le da el mod, activa o desactiva esa parte del mod por sí
    sola. Con el cursor sobre una opción, la página dice lo que hace.
  - Una página propia del mod, si tiene, se abre por el nombre que le da.
  - **NEEDS**, una fila por cada mod que necesita, atenuada mientras ese mod está instalado y activado; elígela para
    ir a la página de ese mod.
  - **DETAILS** muestra sus detalles como una tabla sobre su descripción. Arriba y abajo desplazan la descripción.
  - **PICTURES**, para un mod con vistas previas, las muestra sobre toda la pantalla. Confirma, toca, o pulsa o
    desliza a izquierda y derecha para la siguiente y la anterior; cancelar vuelve atrás. Si sus imágenes no se
    pudieron descargar, la página dice **NO PICTURE** y se queda.
  - **X UPDATE**, un botón en la esquina, para un mod de un repositorio, instala la versión más reciente de allí hecha
    para tu juego, si es más nueva que la instalada. Un mod de un archivo tiene en su lugar **X READ AGAIN**, que toma
    sus archivos como están ahora, para quien lo está haciendo.
  - **Y UNINSTALL**, el otro botón, pregunta primero **YES** o **NO**: **A CONFIRM** quita el mod, **B CANCEL** lo
    conserva.
- **BROWSE** lista todos los mods que los repositorios ofrecen a tu juego: el repositorio propio del juego, siempre, y
  los que añadas. Cada uno muestra su versión, **INSTALLED**, o ↑ y una versión más nueva, iluminada. Elige uno para
  ver sus **DETAILS** y sus **PICTURES**, e instálalo con **X INSTALL**, actualízalo a una versión más nueva con
  **X UPDATE**, o quítalo con **Y UNINSTALL**. Dos filas sobre la lista la acotan:
  - **TAG** deja los mods con una etiqueta. Izquierda y derecha, o elegirlo, pasan a la etiqueta siguiente o a la
    anterior; tras la última viene **ALL**.
  - **FIND** pide palabras, y deja los mods cuyo nombre, autor, descripción o alguna etiqueta las contiene.
    Escríbelas y pulsa Intro; Escape, o cancelar en un mando, deja de pedirlas.
- **REPOSITORIES** lista los repositorios, cada uno con cuántos mods ofrece. **ADD** pide un repositorio de GitHub,
  como `propietario/repositorio` (también sirve una dirección `https://github.com/...`). **A REMOVE** sobre uno que
  añadiste pregunta primero **YES** o **NO**, con **A CONFIRM** y **B CANCEL**. Los mods que instalaste de él se
  quedan.
- **SEL IMPORT**, un botón en la esquina de MODS e INSTALLED, abre el selector de archivos de tu sistema. Elige el archivo de un mod (`.zip`); el zip de un paquete de
  shaders de RetroArch tal como lo descargaste, o un solo shader (`.slang`, `.glsl`), que el juego instala como un mod
  propio
  ([Filtros de shaders de RetroArch](retroarch-shaders.es.md)); o una hoja de sprites de SpriteSomething (`.png`), que
  el juego convierte en un conjunto de sprites y instala como un mod propio
  ([Conjuntos de sprites de Samus](samus-sprites.es.md)); o un pack de música MSU-1, en su zip o eligiendo una de sus
  pistas (`.pcm`), que trae el resto de su carpeta ([Música personalizada](custom-music.es.md)).

Los **DETAILS** de un mod dan su versión y su autor, las versiones del juego para las que está hecho, el repositorio del
que viene, sus etiquetas, los mods que necesita y aquellos junto a los que no puede ir, si cambia el juego, y lo que
hace.

Un mod instalado con el mismo id que uno ya instalado ocupa su lugar, y conserva si está activado. Si un mod no se puede instalar, la página dice por qué, y lo que estaba instalado queda como estaba. Las imágenes de un
mod ofrecido solo se descargan donde la página las muestra: en su página, y en BROWSE a la derecha en una pantalla
ancha.

## Cómo se ponen los mods sobre el juego

Cada archivo que el juego lee se busca en los mods activados, de arriba abajo de la lista, y después en los recursos
propios del juego.

- **Un archivo** (una imagen, un sonido, una pieza de música) se lee del primer mod que lo tiene.
- **Un archivo de datos** (`.json`) se lee valor por valor: cada valor viene del primer mod cuya copia del archivo lo da,
  y un valor que ningún mod da viene del propio juego. Un mod cambia solo los valores que nombra, por profundo que estén
  en el archivo. Un valor que un mod da como `null` es `null`: no se pregunta por él a los mods de debajo ni al juego.

Las opciones activadas de un mod se colocan sobre los archivos propios del mod, una opción más arriba en la lista del mod
sobre las de debajo.

## Partidas guardadas

Una partida guardada no lleva nada de tus mods. Se juega con ellos como los tiene ahora la página MODS: lo que activas, actualizas o
desinstalas ahí vale para todas las partidas. Una partida guardada en una sala que solo da un mod necesita ese mod activado.

## Cuando un mod está mal

Si algo de un mod está mal, el juego se detiene al llegar a ello, en una pantalla que dice qué mod, qué archivo y qué pasa. **TITLE**
lleva al título y **MODS** a la página del mod. A su autor le interesará saber lo que dice la pantalla.

Un mod puede tener código. No llega a tus archivos, ni a la red, ni a otros mods. Si no acaba nunca, el juego lo dice, y Escape, el
Start de un mando o un toque en la pantalla lo detiene.

## TAS SYNC

Con **TAS SYNC** activado, el juego se ciñe al original fotograma a fotograma. Un mod que pueda cambiar el juego queda
apartado entonces. Los archivos propios de un mod, y cada una de sus opciones, se juzgan por separado: una parte es solo
de aspecto o de sonido cuando todos sus archivos son de estos tipos, y solo esas partes siguen activas con TAS SYNC:

- imágenes (`.png`);
- sonidos y música (`.ogg`), y tus propias pistas de música (`.pcm`, `.wav`);
- la lista de capas de un sonido (`.layers.json`);
- idiomas (`languages/`);
- filtros (`filters/`);
- los colores de Samus (`samus/colours.json`), que da un conjunto de sprites;
- los nombres de las imágenes (`pictures.json`);
- esquemas de control (`controls/`), aunque TAS SYNC se juega con CLASSIC.

Los detalles de un mod dicen CHANGES PLAY de un mod con alguna parte que lleva cualquier otra cosa.

## Versiones del juego

Un mod dice para qué versiones del juego está hecho como NuGet escribe un rango de versiones:

| Rango | Versiones del juego |
| --- | --- |
| `1.5.0` | la 1.5.0 y todas las posteriores |
| `[1.5.0, 2.0.0)` | desde la 1.5.0, hasta la 2.0.0 sin incluirla |
| `[1.5.0, 2.0.0]` | desde la 1.5.0 hasta la 2.0.0 |
| `(, 2.0.0]` | hasta la 2.0.0 |
| `[1.5.0]` | solo la 1.5.0 |

Un corchete incluye su extremo, y un paréntesis lo deja fuera. Una versión de prueba va antes que su versión final, así
que `1.5.0-test.3` va antes que `1.5.0`: escribe `1.5.0-test` para incluir también las versiones de prueba de la 1.5.0.
**BROWSE** ofrece cada mod en su versión más reciente hecha para tu juego, e **IMPORT** instala solo un mod hecho para
él. Un juego que hayas compilado tú no tiene versión, y acepta cualquier mod.

## Crear mods

Cómo crear un mod, darle opciones, etiquetas y vistas previas, y publicarlo: [Crear mods](modding.es.md).
