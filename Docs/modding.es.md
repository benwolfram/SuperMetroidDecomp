# Crear mods

[English](modding.md) · **Español**

Un mod es una carpeta de archivos que el juego coloca sobre sus propios recursos. Puede cambiar las imágenes, la música,
los sonidos, los textos y los filtros del juego, y los valores de los que está hecha su jugabilidad; y puede añadir enemigos,
objetos, salas, reglas y código, de lo que trata [Añadir cosas al juego](modding-new-things.es.md). Esta guía es para
crear y publicar mods. Para buscarlos, instalarlos y activarlos, consulta [Mods](mods.es.md).

## Empieza por los recursos del juego

Los recursos del juego son todos los archivos que lee. Se crean a partir de tu ROM la primera vez que el juego arranca,
y se guardan en una carpeta llamada `assets`: junto al ejecutable del juego en Windows y Linux, y en la carpeta propia
del juego en el almacenamiento del dispositivo en Android. Son JSON, PNG y OGG sencillos, hechos para leerlos y
cambiarlos.

Un mod da archivos en las mismas rutas que los recursos. Para saber qué cambiar, busca en `assets` el archivo que lo
contiene. Los formatos de los archivos de datos se describen en [los formatos de los recursos](../godot/engine/content/asset-formats.md).

## Cómo se colocan los archivos de un mod sobre los del juego

- **Un archivo** (una imagen, un sonido, una pieza de música) se lee entero del primer mod que lo tiene.
- **Un archivo de datos** (`.json`) se lee valor por valor. Da solo los valores que cambias: cada valor viene del primer
  mod cuya copia del archivo lo da, y un valor que ningún mod da viene del propio juego. Un objeto se coloca clave por
  clave por profundo que esté, así que un mod cambia un valor dentro de él y deja el resto.
- **Una lista** (`[...]`) se toma entera del primer mod que la da. Donde un archivo da nombre a sus cosas, como
  `samus/samus.json` a sus `mediums` y un arma a sus `variants`, son un objeto, así que un mod cambia una por su nombre.
- **`null`** es un valor: un mod que da `null` para una clave da `null`, y no se pregunta por ella a los mods de debajo
  ni al juego. En una sala, quita la cosa de ese nombre.

Para cambiar cuánto salta Samus en el agua, por ejemplo, el `samus/samus.json` de un mod da solo ese valor:

```json
{ "mediums": { "water": { "jump_speed": 5.5 } } }
```

Un mod más arriba en la lista INSTALLED del jugador gana sobre los mods de debajo.

### Imágenes

El juego pide una imagen por su nombre, una ruta como `samus/body/running_aim_diagonal_down_left_pose_run_0.png`. Los
recursos guardan cada imagen una vez, en `pictures/<xx>/<id>.png`, y `pictures.json` enumera cada nombre con el id del
archivo que la muestra, cómo se gira a partir de él (`turn`: 1 volteada de izquierda a derecha, 2 boca abajo, 4 con los
ejes cambiados) y su tamaño en píxeles del juego. Un mod cambia imágenes de una de dos maneras:

- **Por nombre:** un PNG en la ruta del nombre de una imagen se muestra para ese nombre, tal cual.
- **Por lo que muestra:** el `pictures.json` de un mod da los nombres que cambia, colocado sobre el del juego como los
  valores de cualquier archivo de datos, y los archivos guardados que nombra, en `pictures/<xx>/<id>.png` dentro del mod.
  Un nombre al que el mod da un `id` nuevo muestra el archivo del mod, girado como dice su `turn`. Así un solo dibujo
  sirve para todos los nombres que lo muestran, entre ellos sus reflejos y giros.
- **Por partes:** un nombre del `pictures.json` de un mod puede dar `parts` en lugar de un `id`: imágenes guardadas en
  archivos, cada una con dónde cae su esquina (`x`, `y`), un `turn` opcional y, para un trozo de la imagen y no toda ella,
  `from`, dónde empieza el trozo en ella, a lo ancho y a lo alto, y su ancho y su alto. Se dibujan en orden, cada una sobre las
  anteriores, dentro del `size` del nombre. Así un mod dibuja una imagen que el juego no tiene a partir de las del
  juego. El mod más alto que da a un
  nombre un `id` o `parts` dice cuál de los dos tiene.

## La carpeta de un mod

```
mi-mod/
├── mod.json
├── samus/
│   └── samus.json
├── previews/
│   ├── 1.png
│   └── 2.png
└── options/
    └── floaty/
        └── samus/
            └── samus.json
```

- `mod.json`: el manifiesto del mod, más abajo. Un mod publicado en un repositorio no tiene uno propio: lo describe el
  `mods.json` del repositorio.
- Todo lo demás va en la ruta de un recurso, salvo las vistas previas, que van donde el manifiesto las nombra, y
  `options/`, que lleva los archivos de cada opción.

## El manifiesto

```json
{
  "id": "mi-mod",
  "name": "Mi mod",
  "version": "1.0.0",
  "author": "Yo",
  "description": "Samus salta más alto en el agua, y flota como en la luna si quieres.",
  "game_versions": "[1.5.0, 1.6.0)",
  "source": "yo/mis-mods",
  "tags": ["physics", "water"],
  "previews": ["previews/1.png", "previews/2.png"],
  "options": [
    { "id": "floaty", "name": "Floaty", "description": "Samus cae más despacio.", "on": false }
  ]
}
```

| Clave | | Qué es |
| --- | --- | --- |
| `id` | obligatoria | Por lo que se conoce el mod: letras minúsculas, cifras, `-` y `_`, empezando por una letra o una cifra. Un mod instalado con un id ya instalado ocupa su lugar. |
| `name` | obligatoria | Su nombre, como lo muestra la página MODS. |
| `version` | obligatoria | Su versión, escrita como la escribe NuGet: `1.0.0`, `1.2.0-test.1`. |
| `author` | | Quién lo hizo. |
| `description` | | Lo que hace. |
| `game_versions` | obligatoria | Las [versiones del juego](#versiones-del-juego) para las que está hecho. |
| `source` | | El repositorio de GitHub, `propietario/repositorio`, cuya carpeta `Mods` lo lleva, para que **UPDATE** encuentre allí versiones más nuevas. El juego la escribe para un mod instalado desde un repositorio. |
| `tags` | | Palabras por las que se encuentra. |
| `previews` | | Sus imágenes de vista previa. |
| `options` | | Sus [opciones](#opciones). |
| `requires` | | Los mods que necesita activados, cada uno por su id con las versiones que sirven: `{ "base-mod": "1.2.0" }`, un rango como el de `game_versions`. Desde la versión 2.1.0 del juego. |
| `conflicts` | | Los mods que no pueden estar a su lado, por sus ids: `["other-mod"]`. Desde la 2.1.0. |
| `api` | | Para un mod con [código](modding-new-things.es.md#código): la versión de lo que el juego le ofrece para la que está escrito, `1`. |

## Descripciones, etiquetas y vistas previas

- **Descripción.** Los **DETAILS** de un mod muestran su descripción entera, tras su versión, su autor y sus
  etiquetas, una página cada vez.
- **Etiquetas.** Los **DETAILS** de un mod enumeran sus etiquetas, **SEARCH** encuentra un mod por ellas, y **TAG** en
  SEARCH encuentra los mods con una de ellas. Da cada etiqueta una vez; las mayúsculas no cuentan.
- **Vistas previas.** Imágenes PNG del mod, por sus rutas en él, que **PREVIEWS** muestra una a una sobre toda la
  pantalla, en el orden dado. Se muestra
  tal cual o ampliada el mayor número entero de veces que cabe: una imagen de 128 por 112 se muestra al doble. Una captura
  del juego a su propio tamaño mide 256 por 224. Una mayor no se reduce: se muestra su centro. En
  BROWSE las vistas previas de un mod se descargan al elegir **PREVIEWS**, así que el jugador las ve antes de instalarlo.

## Opciones

Las opciones son partes de un mod que el jugador activa y desactiva por separado, en la página del mod. Los archivos de
cada opción van en la carpeta del mod `options/<id>/`, ordenados como los archivos propios del mod, y se colocan sobre
el juego solo mientras el mod y la opción están activados.

```json
"options": [
  { "id": "heavy", "name": "Heavy", "description": "Samus cae con más fuerza.", "on": false },
  { "id": "floaty", "name": "Floaty", "description": "Samus salta más alto.", "on": true }
]
```

- **id**: letras minúsculas, cifras, `-` y `_`, empezando por una letra o una cifra; da nombre a la carpeta de la opción.
- **name**, **description** (opcional): como las muestra la página del mod. La descripción se muestra mientras el cursor
  está sobre la opción, en dos líneas como mucho.
- **on**: si la opción está activada cuando se instala el mod, hasta que el jugador la cambie.

Una opción sin carpeta no se ofrece. Las opciones activadas se colocan
sobre los archivos propios del mod, y una opción más arriba en la lista sobre las de debajo cuando las dos dan un valor.
Lo que el jugador eligió se guarda cuando el mod se actualiza, para las opciones que sigue teniendo.

## TAS SYNC

Con **TAS SYNC** activado, el juego se ciñe al original fotograma a fotograma, y todo lo que pueda cambiar el juego queda
apartado. Los archivos propios de un mod, y cada una de sus opciones, se juzgan por separado. Una parte es solo de
aspecto o de sonido, y sigue activa con TAS SYNC, cuando todos sus archivos son de estos tipos (el código, `.luau`, nunca lo es, salvo el de un esquema de control):

- imágenes (`.png`);
- sonidos y música (`.ogg`), y pistas de música (`.pcm`, `.wav`);
- la lista de capas de un sonido (`.layers.json`);
- idiomas (`languages/`);
- filtros (`filters/`);
- los colores de Samus (`samus/colours.json`);
- los nombres de las imágenes (`pictures.json`);
- esquemas de control (`controls/`), aunque TAS SYNC se juega con CLASSIC.

Un mod con cualquier otra parte muestra CHANGES PLAY entre sus detalles. Para que los jugadores conserven el aspecto de
un mod con TAS SYNC, pon lo que cambia el juego en una opción.

## Versiones del juego

`game_versions` es un rango de versiones como lo escribe NuGet:

| Rango | Versiones del juego |
| --- | --- |
| `1.5.0` | la 1.5.0 y todas las posteriores |
| `[1.5.0, 2.0.0)` | desde la 1.5.0 hasta la 2.0.0, sin incluirla |
| `[1.5.0, 2.0.0]` | desde la 1.5.0 hasta la 2.0.0 |
| `(, 2.0.0]` | hasta la 2.0.0 |
| `[1.5.0]` | solo la 1.5.0 |

Un corchete incluye su extremo, y un paréntesis lo deja fuera. Una versión de prueba va antes que su lanzamiento, así que
`1.5.0-test.3` va antes que `1.5.0`: escribe `1.5.0-test` para incluir también las versiones de prueba de la 1.5.0. Un
juego que hayas compilado tú no tiene versión, y acepta cualquier mod.

## Probarlo

Comprime la carpeta del mod en un zip, con `mod.json` en la raíz del zip o en la raíz de su única carpeta, e
impórtalo con **IMPORT** en la página MODS. Vuelve a importarlo tras un cambio: un mod del mismo id ocupa el lugar del
instalado, y conserva su lugar en el orden, si está activado y cómo están sus opciones. Si no se puede instalar, la
página dice por qué, y lo instalado sigue como estaba. Para probar cambios pequeños sin importar otra vez, mira
[Cuando algo está mal](modding-new-things.es.md#cuando-algo-está-mal).

## Publicarlo en un repositorio

Cualquier repositorio de GitHub lleva sus mods como el propio del juego, en una carpeta `Mods` en su raíz. Los jugadores
lo añaden en **REPOSITORIES** de BROWSE como `propietario/repositorio`.

```
Mods/
├── mods.json
└── mi-mod/
    ├── 1.0.0/
    │   ├── samus/
    │   │   └── samus.json
    │   └── previews/
    │       └── 1.png
    └── 1.1.0/
        └── ...
```

`Mods/mods.json`, el manifiesto de versiones del repositorio, nombra cada mod por su id, con cada versión suya y las
versiones del juego para las que está hecha. Los archivos de una versión están en `Mods/<id>/Release/<versión>/`. Lo demás que se guarde en `Mods/<id>/`,
junto a `Release`, como las herramientas y las pruebas del mod, nunca se descarga.

```json
{
  "mods": {
    "mi-mod": {
      "name": "Mi mod",
      "author": "Yo",
      "description": "Samus salta más alto en el agua.",
      "versions": {
        "1.0.0": "[1.5.0, 1.6.0)",
        "1.1.0": "1.6.0"
      },
      "tags": ["physics", "water"],
      "previews": ["previews/1.png"],
      "options": []
    }
  }
}
```

Las claves son las del manifiesto, salvo `versions`, que ocupa el lugar de `version` y `game_versions`. `requires`, `conflicts` y
`api` no se dan aquí, donde un juego anterior a la versión 2.1.0 los rechazaría, sino en un archivo `needs.json` en la raíz de la
carpeta de cada versión que los tenga: `{ "api": 1, "requires": { "base-mod": "1.2.0" } }`. Las `previews`
son rutas en la carpeta de cada versión. El juego escribe el `mod.json` de un mod instalado a partir de esta entrada,
con `source` el repositorio.

El juego lee el repositorio en su commit más reciente. El repositorio del propio proyecto se lee en la rama de la que salió
el juego del jugador: una versión publicada en su rama de versión (`release/vX.Y.0` para cada X.Y.Z), una versión
inestable en main. La carpeta de una versión no lleva `mod.json`, ni submódulos, ni archivos guardados con Git LFS. **BROWSE** ofrece
cada mod en su versión más reciente hecha para el juego del jugador, y **UPDATE** instala una más nueva.

## Compartirlo como archivo

Para compartir un mod como archivo, comprime su carpeta como para [probarlo](#probarlo). Dale un `source` para que
**UPDATE** encuentre versiones más nuevas en tu repositorio.

## Tipos de mods

- [Música personalizada (packs MSU-1)](custom-music.es.md)
- [Filtros de shaders de RetroArch](retroarch-shaders.es.md)
- [Conjuntos de sprites de Samus](samus-sprites.es.md): usa **IMPORT** con una hoja de SpriteSomething, que el juego
  convierte en un mod, o haz tú mismo un mod con sus imágenes y colores.
- Idiomas: un archivo en `languages/`, con el nombre del idioma, que tenga todos los nombres del archivo en inglés,
  entre ellos `language`, el nombre propio del idioma, y `language_flag`, la bandera de su país en Unicode (`"🇧🇷"`),
  que la opción LANGUAGE muestra a su lado.
- Física: el `samus/samus.json` de un mod da los valores del movimiento de Samus que cambia, y su `decisions.json` activa
  cualquiera de [las reglas](modding-new-things.es.md#decisiones-reglas-del-juego) que el juego tiene y el original no. (Antes de la
  versión 2.1.0 del juego, las reglas eran `rules` en `samus/samus.json`.)
- Enemigos, objetos, salas, reglas, jefes y formas de jugar nuevos: [Añadir cosas al juego](modding-new-things.es.md).
- Armas: el `samus/weapons/<arma>.json` de un mod da los valores de un arma que cambia, entre ellos sus esperas entre
  disparos. Las formas de un arma con cada conjunto de equipo, sus `variants`, se nombran por sus rayos (`wave_ice`,
  `spazer_plasma`, `hyper`), así que un mod cambia una por su nombre.
- El aleatorizador: el mod Randomizer del propio proyecto es una forma de jugar escrita en Luau (`modes/randomizer.json`,
  su código en `randomizer/`), y sus archivos son suyos, que su código lee como los ponen los mods activados, así que un mod
  puesto encima los cambia. Su `randomizer/randomizer.json` da con qué se aleatorizan las partidas nuevas: con qué funciones empieza la página (`items`, `areas`, `map`)
  y en qué dificultad (`difficulty`: `easy`, `medium` o `hard`), las áreas cuyas puertas quedan como están
  (`kept_areas`), con qué cuenta cada una de las tres dificultades (`difficulties`, con las tres: las técnicas y las
  estrategias con nombre, `techniques` y `notables`, la pista más corta en que cargar el Speed Booster, `runway`, en una sala
  caliente, `heated_runway`, y para rodar después a toda velocidad, `ball_runway`, cuántas actualizaciones de la carga de un
  shinespark le perdona al jugador, `charge_spared`, cuántas veces la energía que el calor, la lava y el ácido quitan a quien
  no pierde tiempo se cuenta, `energy_share`, lo bueno que se cuenta que es el jugador en el combate con cada jefe, de 0 a 1,
  `phantoon`, `draygon`, `ridley`, `botwoon` y `mother_brain`, y cuántas veces los tiempos de
  Map Rando da un mundo de MAP para escapar, `escape_timer_multiplier`), las capacidades con que empieza
  el jugador (`starting`), cuántos pares de puertas de cada color se reparten en un mundo de MAP (`doors`: `red`, `green`, `yellow`), cómo se colocan los objetos (`placement`, cada objeto por su
  archivo de datos: cuántas veces su parte justa se colocan en cada paso los que aún no se han colocado, `rate`; cuáles
  tienden a salir pronto, `early`, y tarde, `late`, y cuál sale el último, `last`; cuáles llenan un lugar que no abre nada,
  `fillers`, y de cuáles se coloca uno en cuanto hay sitio, `early_fillers`; dos que salen en ese orden, `in_order`, y dos
  que se cambian el puesto al azar, `traded`; y la parte de la munición encontrada con la que cuenta la lógica,
  `ammunition_counted`), y cuántas disposiciones y segundos de procesador puede tomar (`attempts`, `seconds`). Su
  lógica es el `randomizer/logic.json` a su lado, los mapas de los que saca MAP, `randomizer/maps.json` (cada sala, área y
  salida que nombran los mapas, una vez, `rooms`, `areas` y `exits`, una sala nombrada por la ruta de su archivo dentro de
  `rooms/` sin `.room`, como `crateria/landing_site`, y una salida como `sala|salida`; cada mapa una línea de `maps`, que
  las numera desde 0: el lugar de cada sala en el orden de `rooms`, como `área,columna,fila` separados por `/`, luego `;`,
  luego adónde lleva cada salida en el orden de `exits`, como el número de la salida a la que lleva separados por `/`,
  vacío donde no lleva a ninguna parte y se tapia; junto a los mapas, `shapes`, las celdas que una sala ocupa en ellos
  cuando no son las suyas, en filas de `#` y `.` separadas por `/`), y los
  tiempos de la huida con que se cronometra un mundo de MAP, `randomizer/escape.json` (dónde empieza, `start`, y acaba,
  `ship`, cada uno una `room`, nombrada como los mapas nombran las salas, y una `exit`, y los `ways` de cada sala de una salida a otra, `from` y `to`, en `seconds`,
  la parte que el multiplicador no escala, `unscaled`, y las condiciones de Map Rando con que vale, `requires`). El creador de
  mapas junto al mod (`Mods/randomizer/Tools/MapMaker`) hace los mapas, y es dueño de cómo se escriben.

## Ejemplos

La carpeta [`Mods`](../Mods) del repositorio propio del juego lleva tres:

- **Example** hace cada cosa que un mod puede hacer, para leerlo y copiar de él: en **New Things**, una sala tras el Lugar de
  Aterrizaje con un enemigo y un objeto nuevos, todo datos; en **Rules**, decisiones y una regla, todo datos; en **Code**, un jefe en
  su arena, con sus disparos, un ascensor que lleva a Samus, un final, una forma de jugar y una página de consejos. Su versión 1.0.0
  cambia un texto.
- **Super Metroid Redux** está hecho de opciones, su **Physics**, su **Heavy Physics** (colocada sobre la física cuando
  las dos están activadas), su **Classic Booster** (colocada también sobre la física: el parche opcional de Redux que
  devuelve al Speed Booster el del cartucho, su `boost_stage_step` 1 y las reglas `boost_outlasts_spin_turn` y
  `spark_costs_nothing` desactivadas), su **Weapon Cooldown**, su **Weapon Tuning**, su **One-Shot Doors**, su **Coloured Samus**, su **X-ray
  Scope**, su **Gunship Landing**, su **Door Speed**, su **Message Boxes**, su **Equipment
  Page**, su **Clear Time**, su **Item Sounds**, su **Fireflea X-ray**, su **Power Bomb Reveal**, su **Missile
  Station**, su **Save Refill**, su **Skip Ceres**, su **Tourian Doors**, su **Enemy Drops**, su **Quicksand**, su
  **Spazer + Plasma** y su **Reserve Tanks**, cada una una carpeta de archivos de datos que dan solo los valores que
  Redux cambia. One-Shot Doors da como 1 la `health` de cada tapa de puerta roja (`objects/door_cap_red_<lado>.json`),
  así que un misil la abre. Weapon Tuning da las mechas y los lanzamientos de su bomb spread y, desde la versión
  2.1.0 del juego, como 44 el `charge_updates` del rayo y el `charge_pulse_updates` de ella, la `speed` y la
  `diagonal_speed` propias de cada variante del rayo (`samus/weapons/beam.json`) y el círculo del ataque especial de
  hielo, `ice_special_attack_circle_radius` 96 e `ice_special_attack_circle_hold_updates` 1 (`samus/samus.json`). X-ray
  Scope da como 26 su `xray_widest_half_width`, así que el cono se abre 26 doscientos cincuenta y seisavos de vuelta a
  cada lado, y como 27 su `xray_widening_step`, así que está del todo abierto la primera actualización en que se
  ensancha; y, desde la versión 2.1.0 del juego, como 2 su `xray_swing_step`, cuánto gira el cono cada
  actualización (`samus/samus.json`). Gunship Landing da, desde la versión 2.1.0 del juego, el
  `descent_slows_above` de la nave (`objects/gunship.json`), cuántos píxeles por encima de donde se posa la nave que
  baja a aterrizar pasa de 4.5 píxeles por actualización a 2.5, como 373 en lugar de los 351 del cartucho; las versiones
  anteriores del mod llevan la opción vacía. Door Speed, desde la versión
  2.1.0 del juego, da el ritmo del paso por cada puerta (`rooms/door_passage.json`): su `scroll_step` de 8
  píxeles por actualización en lugar de los 4 del cartucho, así que el desplazamiento tarda la mitad de las
  actualizaciones y lleva a Samus el doble de lejos en cada una, y su `fade_parts` de 6 en lugar de 12, así que cada
  fundido tarda nueve actualizaciones en lugar de quince. Las puertas rápidas de VARIA solo doblan el desplazamiento
  propio del cartucho, así que con las dos el desplazamiento es el de Door Speed. También da a las imágenes de cada tapa
  de puerta el ritmo de Redux (`objects/door_cap_<color>_<lado>.json`, InstructionLists.asm de Redux): una tapa se abre
  en tres actualizaciones, una por cada una de sus imágenes entreabierta, medio abierta y casi abierta, donde el
  cartucho muestra cada una durante cuatro (la gris, y la amarilla que mira a la izquierda) o seis. Al cerrarse tras
  ella, una tapa gris, verde o amarilla muestra su hueco despejado durante ocho actualizaciones en lugar de dos y cada
  imagen siguiente durante una en lugar de dos, aunque la amarilla que mira a la derecha muestra su hueco despejado solo
  una, así que se cierra sin oírse, con su sonido pedido mientras la sala aún aparece; una tapa azul, una que vuelve
  como azul una vez abierta y una roja que mira a la izquierda, a la derecha o abajo muestran su hueco despejado durante
  ocho y se cierran al ritmo del cartucho, una roja que mira a la izquierda o a la derecha con el sonido de la escotilla
  de la nave (`sound:` en su paso); la tapa roja que mira arriba se cierra como la del cartucho. Las versiones
  anteriores del mod llevan las tapas de la opción, sus tapas rojas cerrándose con el sonido propio de la puerta, y
  ningún paso. Message Boxes, desde la versión 2.1.0 del juego, da el `message_hold_updates` de cada objeto
  (`items/<objeto>.json`), cuántas actualizaciones se mantiene su mensaje antes de que una pulsación lo cierre, como 32
  en lugar de los 360 del cartucho ($85:8491); los mensajes de una estación conservan los suyos. Las versiones
  anteriores del mod llevan la opción vacía. Equipment Page, desde la versión 2.1.0 del juego, pone dos
  `panels` en la página de equipo (`pause/pause.json`): la parte de los lugares de objetos del mundo cuyos objetos ella
  ha encontrado, como `045.0%`, en un recuadro titulado ITEMS sobre el recuadro de reservas, y el tiempo que lleva
  jugado, como `01:23:45`, en un recuadro titulado TIME sobre el recuadro del traje. Sus palabras escriben las cifras del
  juego (`languages/`, `{items_found_percent}%`), y sus recuadros son trozos de los de la página (`parts` de
  `pictures.json`). Para dejarles sitio, la `base` de la página se dibuja con trozos de la del cartucho, su lado derecho
  una fila más abajo, y con él bajan una fila los `controls` de ese lado y los lugares de su `selector`. También responde
  que sí a la decisión `suit_search_reaches_last` (`decisions.json`), así que una búsqueda hacia abajo por los trajes de
  algo que tiene, al moverse a la derecha desde los rayos o sus reservas o hacia abajo por la columna, sigue más allá de
  un Spring Ball que no tiene hasta el Screw Attack, donde la del cartucho se queda a un lugar y va a las botas o no se
  mueve ($82:B4C4, `CPX #$000A` en lugar del `#$000C` de Redux). Las versiones anteriores del mod llevan la opción
  vacía. Clear Time, desde la versión 2.1.0 del juego, hace que el tiempo de la partida del final muestre
  los segundos de juego tras los minutos (`cinematics/ending.json`): sus `clear_time_figures` dicen las `words`
  `ending_time_to_the_second`, horas, minutos y segundos, y ponen (`put_up`) juntas las dos cifras de cada número en los
  cinco pasos del cartucho (2, 1, 2, 1, 2), y las
  palabras y las cifras más a la izquierda para dejar sitio, el `ending_clear_time` de `result_texts` en la `x` 48 en
  lugar de la 64 del cartucho y `clear_time_figures` en la `x` 144 en lugar de la 152. Las versiones anteriores del mod
  llevan la opción vacía. Item Sounds, desde la versión 2.1.0 del juego, da a cada tanque de expansión
  (`items/<objeto>.json`: el tanque de energía, el de reserva y los de misiles, supermisiles y superbombas) el `sound`
  `samus_charged_plasma` y un `fanfare` vacío, así que la música de la sala sigue sonando, pero devuelve en el
  `in_shell` de los tanques de misiles, supermisiles y superbombas, cómo se oye uno en una bola chozo, el `sound` vacío
  del cartucho y su `fanfare` `item_fanfare`, ya que Redux deja esos tres como estaban; y a los cuadros de mensaje
  (`messages/box.json`) un `silences_sounds` falso, así que un cuadro deja sonar los sonidos, y un
  `fanfare_silences_sounds` verdadero, así que los sonidos se siguen parando con una fanfarria. Las versiones anteriores
  del mod llevan la opción vacía. Fireflea X-ray responde, desde la versión 2.1.0 del juego, que sí a dos
  decisiones (`decisions.json`). Por `scope_shows_rock_behind`, en cualquier sala cuyos bloques ve, el visor de rayos
  X muestra dentro de su cono, bajo los tiles de la sala, los fondos que se desplazan con la sala, la roca que la sala
  dibuja detrás de sí. Por `scope_sees_through_darkened_rooms` ve también los bloques ocultos de una sala que oscurecen sus Firefleas, levanta su
  oscuridad mientras mira y oscurece la sala fuera de su cono, como en cualquier otra sala. El del cartucho no muestra
  ningún fondo en su cono y no ve ningún bloque en una sala de Firefleas. Las versiones anteriores del mod llevan la
  opción vacía. Power Bomb Reveal da como `bomb` y `power_bomb` el `hidden_until` de los bloques de Super Misil
  (`blocks/shot_block_respawning_super_missile_block.json` y `blocks/shot_block_permanent_super_missile_block.json`), de
  los bloques que se desmoronan (`blocks/special_respawning_crumble1x1.json` y los otros siete
  `blocks/special_*_crumble*.json`) y de los bloques de Speed Booster (`blocks/special_respawning_speed_block.json`,
  `blocks/special_permanent_speed_block.json` y `blocks/special_brinstar_respawning_speed_block.json`), así que la
  explosión de una Power Bomb muestra uno oculto por lo que es, como la de una bomba, y lo deja entero. La del cartucho
  los deja ocultos: sus preparaciones ($84:CF67 y $84:CFA0) guardan solo la reacción a una bomba. El cambio de Redux a
  la preparación de los bloques que se desmoronan y de Speed Booster ($84:CFA9) sale de ella antes de tiempo, así que
  guarda la reacción a cualquier explosión. Las versiones anteriores del mod llevan la opción vacía. Missile Station da,
  desde la versión 2.1.0 del juego, como `missiles`, `super_missiles` y `power_bombs` los `refills` de la
  estación de misiles (`objects/missile_station.json`), así que llena los tres a la vez al terminar, donde la del
  cartucho llena solo los misiles, y como true su `works_when_full`, así que la toma, trabaja y dice que ha terminado
  aunque esté llena, donde la del cartucho la rechaza en cuanto sus misiles están llenos. Las versiones anteriores del
  mod llevan la opción vacía. Save Refill da, desde la versión 2.1.0 del juego, los `fills_before_asking` de
  la estación de guardado (`objects/save_station.json`): antes de preguntar si guardar la retiene y llena su `energy` y
  su `reserve_energy` de 5 en 5 por actualización y sus `missiles`, `super_missiles` y `power_bombs` de 2 en 2, sin
  pasar del máximo, y pregunta cuando todo está lleno, así que la partida guardada lo conserva lleno. La estación del
  cartucho no llena nada. Las versiones anteriores del mod llevan la opción vacía. Skip Ceres, desactivada salvo que se
  elija, da, desde la versión 2.1.0 del juego, dónde empieza una partida nueva
  (`menus/new_game.json`): su `opening` false, su `room` y su `entry_point` la nave de Samus en el Landing Site, y
  `saved_first` true. Elegida su dificultad, una partida nueva no tiene introducción ni Ceres, sino que se guarda
  en el acto en la nave, muestra ese lugar en su mapa y se retoma desde allí como una
  partida guardada en la nave, como el START GAME de Redux manda una partida nueva a la primera estación de carga de
  Crateria por el camino de depuración del cartucho ($82:EEB7). En el cartucho se ve la introducción y ella
  empieza en Ceres. Las versiones anteriores del mod llevan la opción vacía. Tourian Doors, el Fixed Tourian Unlocked
  Doors de Redux, da, desde la versión 2.1.0 del juego, una regla (`rules.json`) que en el momento
  `baby_metroid_let_go`, cuando el Metroid bebé ha dejado a Samus con menos de 2 de energía y la suelta, registra
  `baby_metroid_let_samus_go`, donde Redux marca el bit del Torizo de Tourian ($A9:F29A); y hace de las puertas derechas
  de la sala de Dust Torizo y de la de Big Boy (`rooms/tourian/`), el camino de vuelta desde el Metroid bebé, tapas de
  puerta gris retenidas (`held_shut_by`) hasta que se registra ese hecho y recordada una vez
  abierta, como las puertas grises de Redux allí esperan ese bit y guardan sus bits de puerta ($8F:C823, $8F:C836).
  Cuando ella entra por primera vez en la sala de Big Boy, otra regla registra `baby_metroid_music_skipped`, donde Redux
  marca un evento ($8F:E9A0), así que desde entonces esa sala no tiene Metroid bebé ni el Sidehopper que este deja seco,
  y en ella y en las dos salas anteriores suena la música de Tourian ($8F:DC45, $8F:DCDD, $8F:E9A8). Las
  del juego dejan esas puertas azules, para que una partida guardada antes de Mother Brain nunca quede encerrada
  (#4420); las del cartucho son puertas grises que nunca se abren. Las versiones anteriores del mod llevan la opción
  vacía. Enemy Drops da, en todas las versiones del mod, los `drops` de cada enemigo cuyas probabilidades de botín Redux
  reescribe en el banco $B4 ($B4:F1F4 a $B4:F4B7) (`enemies/<enemigo>.json`, `nothing`, `minor` y `major`), y los
  botines de la lava de un Magdollite y de las esporas de Spore Spawn (`shots`, como los `drops` de su `projectile`): la
  mayoría ya no deja nada y ofrece un Super Missile y una Power Bomb con 60 de 255 cada uno, donde los del cartucho
  ofrecen 5 o 10. Quicksand da como 0 el `moving_contact_speed` de la superficie de arena movediza, lo que tira de ella
  hacia abajo en una actualización en que sube o cae dentro, por los 2 píxeles del cartucho, y como 0.00390625 (un
  256avo de píxel) el de `eased`, con el Gravity Suit, por 2 ($84:B48B); y como 6 su `rise_limit` y el `rise_limit` de
  `eased`, lo más rápido que la deja subir, por los 2.5 y 3.5 del cartucho ($84:B493), así que un salto sale de ella a
  toda velocidad (`blocks/air_quicksand_surface.json`). Quieta se hunde como en el cartucho ($84:B48F). El
  `contact_speed` de una caída de arena rápida es 0 por los 1.75 del cartucho ($84:B4B6,
  `blocks/air_fast_sandfall.json`), así que ya no tira de ella hacia abajo. Las versiones anteriores del mod llevan la
  opción vacía, ya que su Physics tiene el mismo cambio. Spazer + Plasma deja que el Spazer y el Plasma Beam estén
  activados juntos: el `apart` de la página del equipo está vacío (`pause/pause.json`, $82:AFD6) y recoger uno ya no
  desactiva el otro (`items/spazer_beam.json`, `items/plasma_beam.json`, `switches_off` vacío, $84:88C5). Da las
  variantes del rayo de los dos juntos, con el Wave Beam, el Ice Beam o ambos (`samus/weapons/beam.json`): los golpes de
  Redux, 350, 450, 400 y 500, cargados 1050, 1350, 1200 y 1500 ($93:83A1, $93:83C1), los tipos, sonidos y paredes del
  Plasma Beam, así que los enemigos los reciben como reciben el Plasma Beam, y como 2000 el `damage` del hyper beam
  ($93:83BF). Todos los rayos vuelan a la `speed` y la `diagonal_speed` del cartucho, como son las velocidades de Redux
  con la opción activada ($90:B1B3, $90:FEC0); la opción está por encima de Weapon Tuning, así que gana a sus
  velocidades. Sus líneas de tiempo muestran tres rayos de plasma en los colores del Spazer, del Wave Beam o del Ice
  Beam, dibujados con trozos de los disparos del juego (`parts` de `pictures.json`). Sus rayos muestran los colores del
  Spazer, o del Spazer con el Wave Beam, el Ice Beam o ambos (`beams` de `samus/colours.json`, $90:FF20), su destello de
  carga es el del Plasma Beam (`samus/samus.json`, $90:FF40), y el quinto color del Power Beam es $10A0 por $10AD, como
  lo deja la palabra de Redux en $90:C3E8 (`shades`). Cambia el juego, así que está desactivada con TAS SYNC. Las
  versiones anteriores del mod llevan la opción vacía. Reserve Tanks, los arreglos de los tanques de reserva de Nodever2
  y Benox50, da, en todas las versiones del mod, como true el `fills` del tanque de reserva (`items/reserve_tank.json`),
  así que uno recogido llena sus reservas hasta su nueva capacidad, como la concesión de Redux guarda esa capacidad como
  lo que contienen ($84:8986); la del cartucho no da nada de ella. Desde la versión 2.1.0 del juego responde
  que sí a tres decisiones (`decisions.json`). Por `reserves_keep_the_rest` un rellenado, por las propias reservas o vertido en la pantalla
  de pausa, toma de ellas solo lo que ella necesitaba y termina en la actualización siguiente a la última, como el de
  Redux termina en cuanto la encuentra llena o a ellas vacías ($82:DC46, $82:AF4F); el del cartucho las vacía de lo que
  queda al llenarse ella. Por `refill_holds_safety` cada actualización de un rellenado por
  las propias reservas, también la última, suma uno a lo que le queda de su protección tras un daño antes de que se
  descuente, como el rellenado de Redux hace cada fotograma ($82:DC34), así que sale de él tan protegida como entró; la
  protección del cartucho se agota bajo el rellenado, y un golpe justo después la alcanza. Y por
  `pouring_can_stop` verterlas a mano se detiene cuando el
  selector sale de la línea de vertido, como la página de Redux pone a cero su cuenta siempre que el selector está fuera
  de esa línea ($82:AC52, $82:DC60), y con una pulsación mientras vierte, volviendo el selector a la línea de arriba
  ($82:AF57); la del cartucho sigue sola cuando el selector vuelve y no hace caso de una pulsación.
  Coloured Samus no trae imágenes. El extractor dibuja a Samus en color para cada una de las cuatro siluetas de la
  página de equipo (`pause/pause_equipment_samus_<traje>_<botas>.png`), a partir de la Samus del final que espera con
  su traje, con las líneas de la silueta que señalan su equipo encima. El `pictures.json` de la opción da a los nombres
  de las siluetas (`pause/pause_equipment_wireframe_<traje>_<botas>.png`) los ids de esas imágenes, y las coloraciones
  de los trajes (`suit_power_0`, `suit_varia_0`, `suit_gravity_0` en `samus/colours.json`) cambian en ellas los colores
  del final por los de cada traje. Necesita la versión 2.1.0 del juego, cuya página muestra la silueta en la coloración
  del traje con que se la ve, así que cualquier mod de sus colores puede colorearla también; Redux 1.0.0 y 1.1.0 la
  listan, y allí no cambia nada.
- **Randomizer** aleatoriza una partida nueva, como forma de jugar, desde la versión 2.1.0 del juego: su carpeta
  `randomizer` da su código, escrito en Luau, la lógica, los mapas y los ajustes de la página, sus tres dificultades entre
  ellos. Sus comprobaciones y su creador de mapas están junto a lo que se descarga, en `Mods/randomizer/Tests` y
  `Mods/randomizer/Tools`.
