# Crear mods

[English](modding.md) · **Español**

Un mod es una carpeta de archivos que el juego coloca sobre sus propios recursos. Puede cambiar las imágenes, la música,
los sonidos, los textos y los filtros del juego, y los valores de los que está hecha su jugabilidad. Esta guía es para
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
  ni al juego.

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

## Descripciones, etiquetas y vistas previas

- **Descripción.** Los **DETAILS** de un mod muestran su descripción entera, tras su versión, su autor y sus
  etiquetas, una página cada vez.
- **Etiquetas.** Los **DETAILS** de un mod enumeran sus etiquetas, **SEARCH** encuentra un mod por ellas, y **TAG** en
  SEARCH encuentra los mods con una de ellas. Da cada etiqueta una vez; las mayúsculas no cuentan.
- **Vistas previas.** Imágenes PNG del mod, por sus rutas en él, que **PREVIEWS** muestra una a una sobre toda la
  pantalla, en el orden dado. Una vista previa mide como mucho la pantalla del juego, 256 por 224 píxeles, y se muestra
  tal cual o ampliada el mayor número entero de veces que cabe: una imagen de 128 por 112 se muestra al doble. Una captura
  del juego a su propio tamaño mide 256 por 224. Una vista previa mayor que la pantalla se rechaza, no se reduce. En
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

Cada opción que el mod enumera tiene su carpeta, y `options/` no lleva nada más. Las opciones activadas se colocan
sobre los archivos propios del mod, y una opción más arriba en la lista sobre las de debajo cuando las dos dan un valor.
Lo que el jugador eligió se guarda cuando el mod se actualiza, para las opciones que sigue teniendo.

## TAS SYNC

Con **TAS SYNC** activado, el juego se ciñe al original fotograma a fotograma, y todo lo que pueda cambiar el juego queda
apartado. Los archivos propios de un mod, y cada una de sus opciones, se juzgan por separado. Una parte es solo de
aspecto o de sonido, y sigue activa con TAS SYNC, cuando todos sus archivos son de estos tipos:

- imágenes (`.png`);
- sonidos y música (`.ogg`), y pistas de música (`.pcm`, `.wav`);
- la lista de capas de un sonido (`.layers.json`);
- idiomas (`languages/`);
- filtros (`filters/`);
- los colores de Samus (`samus/colours.json`);
- los nombres de las imágenes (`pictures.json`).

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
página dice por qué, y lo instalado sigue como estaba.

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
versiones del juego para las que está hecha. Los archivos de una versión están en `Mods/<id>/<versión>/`.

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

Las claves son las del manifiesto, salvo `versions`, que ocupa el lugar de `version` y `game_versions`. Las `previews`
son rutas en la carpeta de cada versión. El juego escribe el `mod.json` de un mod instalado a partir de esta entrada,
con `source` el repositorio.

El juego lee el repositorio en su commit más reciente, y comprueba cada archivo que descarga con el hash que GitHub da de
él. La carpeta de una versión no lleva `mod.json`, ni submódulos, ni archivos guardados con Git LFS. **BROWSE** ofrece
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
- Física: el `samus/samus.json` de un mod da los valores del movimiento de Samus que cambia, y activa, en sus `rules`,
  cualquiera de las reglas que el juego tiene y el original no: `landing_holds_still`, `respin`, `quick_morph`,
  `backflip` y el resto de la lista del juego, y las que el archivo propio del juego deja fuera: `jump_press_spins` (el
  respin de VARIA), `landing_keeps_speed` (speedkeep), `charge_glow_strikes` (la sierra de carga) y `space_jump_at_any_fall` (el Space Jump infinito). `respin` es el de Redux, desde una caída o un
  salto apuntando al frente; `jump_press_spins` es el de VARIA, desde cualquier salto simple o caída salvo apuntando
  abajo con abajo pulsado. Los `speeds` de cada medio dan la ventana del Space Jump, de `space_jump_least_fall` a
  `space_jump_most_fall`.
- Objetos: el `items/<objeto>.json` de un mod da cómo se anuncia un objeto: su `fanfare` (ninguna si está vacía),
  cuántas actualizaciones dura su mensaje (`message_hold_updates`) y el `sound` que pide al recogerlo, en su
  `sound_channel` (`objects` si se deja fuera). El `silences_sounds` de `messages/box.json` dice si un mensaje corta
  los sonidos.
- Ascensores: el `objects/elevator.json` de un mod da el paso de un ascensor en píxeles por actualización, en cada
  sentido: `leaving_up_speed`, `leaving_down_speed`, `arriving_speed`, y cuántas actualizaciones del paso por la
  puerta sigue moviéndose uno que baja (`leaving_down_updates_into_door`). Si se dejan fuera, va a la velocidad del
  cartucho.
- Puertas: el `rooms/door_passage.json` de un mod, un archivo que el juego no tiene, da el paso de una puerta: los
  píxeles por actualización con que se cuadra la vista (`square_pixels_per_update`) y los pasos del desplazamiento por
  actualización (`scroll_steps_per_update`), cada uno 1 si se deja fuera.
- Controles: el `controls/controls.json` de un mod da reglas colocadas sobre la entrada del juego tras las del estilo de
  control, cada una por un nombre propio bajo `rules`: mientras todas las acciones de su `held` estén pulsadas y ninguna
  de su `not_held`, mantiene las acciones de su `gives` (y las pulsa en la actualización en que se pulsó una de `held`)
  y después quita las de su `drops`. Las `on_ground` y `morphed` de una regla la ponen en vigor solo mientras Samus esté
  en el suelo o no, y en la morfosfera o no, según pidan (cualquiera si faltan). Una regla cuyo `latches` es true se
  activa y se desactiva con cada pulsación de su `held`: activa, mantiene las acciones de su `held` y `gives` y quita
  las de su `drops`; inactiva, quita las de su `held`; empieza inactiva. La acción `morph`, que ningún botón da, enrolla
  a Samus en la morfosfera dondequiera que pueda arrastrarse. Las reglas se colocan por orden de su `order` y luego de
  sus nombres, y cada una lee la entrada que dejaron las anteriores. Una acción se nombra como la nombran los controles
  del juego (`attack`, `jump`, `run`, `angle_up`, `angle_down`, `down`, `missile`); un nombre que el juego no conoce es
  un error. TAS SYNC deja de lado todas las reglas. Un mod da también botones propios, cada uno por un nombre propio
  bajo `actions`: sus `buttons` son aquellos en que está hasta que el jugador lo asigna de otro modo (`key:W`,
  `axis:4+`), y sus `words` nombran las palabras de su fila en la página de asignación, el propio nombre de la acción si
  no hay. Una regla lo nombra como nombra los del juego; el juego lo lee solo como lo leen las reglas y las manos. Su
  nombre no puede ser el de una acción ni un control del juego. Las `hands` de un mod, cada una por un nombre propio,
  ponen un objeto en la mano de Samus: mientras todas las acciones de su `held` estén pulsadas, y ella esté en la
  morfosfera o no según pida su `morphed` (cualquiera si falta), el primero de sus `items` que pueda seleccionar
  (`missiles`, `super_missiles`, `power_bombs`, `grapple_beam`, `xray_scope`) está en su mano, y lo que eligió vuelve al
  soltarla. Las manos se prueban tras las del estilo de control, por orden de su `order` y luego de sus nombres; un
  botón de objeto que una mano usa ya no alterna su objeto. La página de mods lee los controles de un mod al activarlo,
  instalarlo o moverlo, y lo vuelve a desactivar, diciendo por qué, si no se pueden tomar.
- Estilos de control: cada estilo que ofrece la página CONTROLS es un archivo de `controls/schemes/`, entre ellos los
  propios del juego, `classic.json`, `gba.json` y `modern.json`, así que un mod cambia uno dando su archivo y añade uno
  dando un archivo de nombre nuevo. El `order` de un estilo lo sitúa entre los demás, sus `words` nombran las palabras
  con que se muestra (`menu_control_style_<nombre>` si faltan), su `item_choice` dice cómo se elige el objeto (`toggle`,
  el botón de selección de objeto pasando por ellos, o `armed`, el objeto en la mano solo mientras se mantiene ARM), y
  sus `hands` y `rules` se escriben como los controles de un mod. El `free_aim` de un estilo deja a Samus apuntar en
  cualquier ángulo mientras todas las acciones de su `held` estén pulsadas y ella esté en el suelo: las direcciones (o
  las acciones que nombran su `up`, `down`, `left` y `right`) giran su puntería hacia su lado `turn_per_update` 256avos
  de vuelta por actualización (2 si falta) en vez de moverla, la puntería se queda donde se sueltan, sus disparos y
  misiles y su rayo enganche salen por ella y vuelan rectos, su brazo toma la pose más cercana y mira hacia su lado, y
  una línea de mira la muestra salvo que `sight` sea false: luz suave con luz que corre por ella y alumbra la sala a su alrededor, hasta la primera pared o enemigo con un punto donde da que echa chispas, o apagándose al alcance del traje: rojo claro y de 88 píxeles con el traje normal, donde vacila, tiene grano y a ratos se corta un instante, rojo oscuro y de 112 con el traje Varia, firme con ondas y un leve pulso que corren a lo largo, verde y sin fin con el traje de gravedad, más fina y con toda su fuerza; se aviva al cargar el rayo, marca con un rombo pequeño dónde caería un misil, se vuelve del azul del gancho sobre un bloque al que el gancho se agarraría, echa chispas del color de lo que toca, se dobla en la superficie del agua según la inclinan sus olas, con un destello donde entra y una línea tenue que rebota cuando la toca de lado, y se apaga con la profundidad bajo el agua, el rojo pronto, el verde apenas, alumbra la lluvia que la cruza, sale y se retira en vez de aparecer de golpe, y se queda en los colores de la SNES; cada stick que nombran sus
  `sticks` (`left`, `right`), empujado, gira su puntería la mitad del camino hacia donde apunta en cada actualización, hasta quedar justo ahí; su cuerpo sigue su puntería por tres de sus poses, mirando arriba con el cañón sobre el casco a unos 11 grados de recto arriba, el cañón inclinado desde la mano, inclinada hacia abajo pasados unos 22 grados bajo el nivel, y en diagonal hacia arriba entre ambas, cada una mantenida un poco más allá de su borde, la mira saliendo de su cañón, deslizándose hasta él en unas pocas actualizaciones cuando un cambio de postura o de lado lo mueve, y su brazo entero gira desde el hombro hasta el ángulo, con la luz de su visor a lo largo de su puntería; su lado se mantiene un poco más allá de recto arriba o recto abajo, y luego mira al otro lado de golpe, sin imágenes de giro, sin moverse de su sitio, y un disparo sale del comienzo de la mira; mirando a la izquierda su cañón queda del lado lejano, y su brazo entero se dibuja detrás del cuerpo y del casco; su puntería llega a todo el círculo, con palanca o cruceta, y un disparo sale a lo largo de la puntería de su propia actualización; la cruceta se detiene en recto abajo y vuelve a subir por el lado pulsado, o por el lado al que mira; hacia abajo desde recto arriba va por el lado al que mira, y fuera de la postura de pie (un salto, el visor de rayos X, un golpe) olvida la puntería libre. Una regla sin `held` ni `not_held` quita siempre sus acciones, y la página de asignación no
  lista fila para una acción que el estilo quita. Un estilo desactivado con su mod deja en vigor el primer estilo.
- Dificultades: cada dificultad con que puede empezar una partida nueva es un archivo de `difficulties/`, solo el
  `normal.json` propio del juego, así que un mod añade una dando un archivo de nombre nuevo; una partida nueva abre la
  página de dificultades solo si se ofrece más de una. El `order` de una dificultad la sitúa, sus `words` nombran su
  fila (`difficulty_<nombre>` si faltan, su descripción las palabras de ese nombre con `_description`), su `fact` se
  registra al empezar una partida en ella y se guarda con ella, y su `mark` nombra las palabras de la selección de
  archivo que marcan esa partida bajo su tiempo. Mientras la partida tiene su hecho y el mod está activo, multiplica
  por `damage_to_samus_times` el daño de un golpe que recibe, antes de su traje, y por `liquid_part_times` la parte de
  un punto del daño continuo que añade un líquido; reduce a la mitad, redondeando hacia arriba, sus disparos de los
  tipos de `halved_shots` (`beam`, `missile`, `super_missile`, `bomb`); no deja ningún objeto que sume a una cantidad
  de `drops_withheld` y deja la mitad de uno de `drops_halved` (`energy`, `missiles`); y hace que una estación de
  guardado llene las cantidades de `save_refill` tanto por actualización antes de preguntar. TAS SYNC la deja de lado.
  **VARIA Hard Mode** da `difficulties/hard.json`, el modo difícil de VARIA.
- Armas: el `samus/weapons/<arma>.json` de un mod da los valores de un arma que cambia, entre ellos sus esperas entre
  disparos. Las formas de un arma con cada conjunto de equipo, sus `variants`, se nombran por sus rayos (`wave_ice`,
  `spazer_plasma`, `hyper`), así que un mod cambia una por su nombre.
- El aleatorizador: el `randomizer/randomizer.json` de un mod enciende la página de las funciones del aleatorizador tras
  la dificultad, y da con qué se aleatorizan las partidas nuevas: con qué funciones empieza la página (`items`, `areas`, `map`),
  las áreas cuyas puertas quedan como están (`kept_areas`), las técnicas y las estrategias con nombre con que cuenta la
  lógica (`techniques`, `notables`), la pista más corta en que cuenta con cargar el Speed Booster (`runway`), cuántas
  veces el daño de una estrategia pide que el jugador lleve en energía (`energy_share`), cuántas veces los tiempos de
  Map Rando da a un mundo de MAP para escapar (`escape_timer_multiplier`), las capacidades con que empieza
  el jugador (`starting`), cuántos pares de puertas de cada color se reparten en un mundo de MAP (`doors`: `red`, `green`, `yellow`), y cuántas disposiciones y segundos de procesador puede tomar (`attempts`, `seconds`). Su
  lógica es el `randomizer/logic.json` a su lado, los mapas de los que saca MAP, `randomizer/maps.json` (cada mapa: el
  lugar de cada sala, `places`, como su sala y `área|columna|fila`, y adónde lleva cada salida que lleva a alguna
  parte, `leads`, cada una como `sala|salida`, una sala nombrada por la ruta de su escena dentro de `res://game/rooms/`
  sin `.tscn`, como `crateria/landing_site`; una salida que no nombra no lleva a ninguna parte y se tapia; junto a los mapas, `shapes`, las celdas que una sala ocupa en ellos cuando no son las suyas, en filas de `#` y `.` separadas por `/`), y los
  tiempos de la huida con que se cronometra un mundo de MAP, `randomizer/escape.json` (dónde empieza, `start`, y acaba,
  `ship`, cada uno una `room`, nombrada como los mapas nombran las salas, y una `exit`, y los `ways` de cada sala de una salida a otra, `from` y `to`, en `seconds`,
  la parte que el multiplicador no escala, `unscaled`, y las condiciones de Map Rando con que vale, `requires`). El mod
  Randomizer del propio proyecto es uno, y sus opciones son
  conjuntos de técnicas más difíciles.

## Ejemplos

La carpeta [`Mods`](../Mods) del repositorio propio del juego lleva estos:

- **Example** cambia un texto: el PLAY del título pasa a ser START.
- **Super Metroid Redux** está hecho de opciones, su **Physics**, su **Heavy Physics** (colocada sobre la física cuando
  las dos están activadas) y su **Weapon Cooldown**, cada una una carpeta de archivos de datos que dan solo los valores
  que Redux cambia.
- **GBA Controls** es un botón GBA ARM propio en `controls/controls.json`, en el gatillo derecho y E, y dos manos:
  pulsado, arma los misiles, o los supermisiles cuando se acaban, y las bombas de energía en la morfosfera, sin tener que
  elegir antes, como en Zero Mission y Fusion.
- **GBA Aim** es un botón GBA AIM propio en `controls/controls.json`, en el gatillo izquierdo y W, y dos reglas: solo
  apunta en diagonal hacia arriba, y con abajo pulsado en diagonal hacia abajo, sin agacharse, como en Zero Mission y
  Fusion.
- **Pad Controls** es un estilo de control, PAD (`controls/schemes/pad.json`), para un mando moderno con la cruceta
  primero, hecho de botones propios (`controls/controls.json`), manos y reglas: Y dispara, B salta, A corre, X lanza el
  rayo enganche al momento; el gatillo derecho pulsado arma los misiles, o las bombas de energía en la morfosfera, y el
  gatillo izquierdo alterna entre misiles y supermisiles (una regla que se engancha); L1 pulsado planta sus pies, el stick izquierdo la apunta justo hacia donde se empuja y la
  cruceta gira su puntería por todo su alcance, con una línea de mira (`free_aim`); R1 inclina su puntería, con abajo
  pulsado en diagonal hacia abajo; L1 y R1 juntos miran por el visor de rayos X; el stick derecho también apunta (`sticks`); cualquier
  stick pulsado la enrolla en la morfosfera y la desenrolla (la acción `morph`).
- **VARIA Tweaks** son los parches de comodidad de VARIA, cada uno una opción hecha solo de datos: **Fast Doors**
  (`rooms/door_passage.json`), **Fast Elevators** (`objects/elevator.json`), **No Item Fanfare** (cada
  `items/<objeto>.json` y `messages/box.json`), y **Respin**, **Speedkeep** e **Infinite Space Jump**
  (reglas en `samus/samus.json`).
- **Auto Run** da `dash_unheld` en `samus/samus.json`: su carrera crece mientras corre sin pulsar correr. **Charge
  Saw** activa una regla allí.
- **Randomizer** aleatoriza una partida nueva, desde la versión 2.0.0 del juego: su carpeta `randomizer` da la lógica,
  los mapas y los ajustes de la página, y sus opciones **Hard** y **Medium**, conjuntos de técnicas más difíciles con
  que cuenta la lógica.
