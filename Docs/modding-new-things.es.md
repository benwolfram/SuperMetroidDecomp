# Añadir cosas al juego

[English](modding-new-things.md) · **Español**

[Cómo se hacen los mods](making-mods.es.md) es por donde se empieza. [Crear mods](modding.es.md) explica qué es un mod, cómo se ponen sus archivos sobre los del juego y cómo se publica. Esta guía
trata de lo que un mod añade: enemigos, objetos, salas, reglas y código. Necesita la versión 2.1.0 del juego o una posterior.

El mod **Example** del proyecto ([`csharp/test-fixtures/example-mod/example/1.1.0`](../csharp/test-fixtures/example-mod/example/1.1.0)), guardado con las comprobaciones del juego y que no
se ofrece a nadie, hace cada una de las cosas de esta guía, con comentarios (en inglés). Su carpeta es el mejor punto de partida.

Casi todo son datos, sin código. Prueba primero con datos: es más corto, y no puede colgarse ni fallar durante el juego.

## Definiciones: qué es una cosa

Una definición es un archivo de datos que dice qué es una cosa. La ruta del archivo es el nombre de la cosa: lo que la coloca,
la suelta o la dispara nombra esa ruta. Un archivo nuevo es una cosa nueva.

Una definición nombra la `scene` del tipo del que está hecha, y da los valores de ese tipo. La forma más corta de crear una es
hacerla a partir de otra y escribir solo lo que cambia:

```json
// enemies/tough_multiviola.json
{
  "made_from": "enemies/multiviola.json",
  "health": 200,
  "contact_damage": 10
}
```

- Lo que está hecho (`made_from`) a partir de otro archivo tiene todo lo que tiene ese, con sus propios valores encima, a
  cualquier profundidad.
- Un valor dado como `null` se quita: el archivo nuevo no lo tiene.
- Cualquier archivo de datos puede hacerse a partir de otro: una sala, un disparo, un bloque.

Las definiciones del juego están en sus recursos (`enemies/`, `bosses/`, `items/`, `objects/`, `blocks/`, ...) y en
[`godot/game/world`](../godot/game/world) del proyecto, que quedan debajo de ellos.

## Objetos y habilidades

Un objeto (`items/<nombre>.json`) da a Samus una pieza de equipo por su nombre. Lo que ese equipo le permite hacer está en
`equipment.json`, como **habilidades**:

```json
// items/my_boots.json
{ "made_from": "items/hi_jump_boots.json", "name": "my_boots", "grants_equipment": "my_boots", "message": "my_boots" }

// equipment.json
{ "equipment": { "my_boots": { "grants": { "high_jump": true, "screw_attack": true } } } }
```

Las palabras del mensaje son `my_boots_title` y `my_boots_description`, en `languages/`. Una palabra que un mod añade se da en
todos los idiomas del juego; el juego avisa si falta en alguno.

[Cada habilidad](mod-api/names.md#abilities), con lo que hace, está en la referencia (en inglés).

## Salas

Una sala es el archivo `rooms/<área>/<sala>.room`. Es JSON: los ajustes de la sala, y `things`, todo lo que hay en ella, cada
cosa con su propio nombre.

```json
{
  "area": "crateria",
  "map_cell": [46, 1],
  "map_cells": [[0, 0]],
  "versions": { "otherwise": { "layout_file": "rooms/crateria/crateria_tube_in_upper_crateria.json", "screens": [2] } },
  "things": {
    "Terrain": { "kind": "terrain", "layout_file": "rooms/crateria/crateria_tube_in_upper_crateria.json" },
    "Guard": { "definition": "enemies/tough_multiviola.json", "at": [176, 120] }
  }
}
```

- Una cosa está hecha de su `definition`, o es de un `kind` de los que forman una sala: `terrain`, `door`, `entry_point`,
  `trigger`, `backdrop`, `liquid`, `camera_zone`, `scripted_sequence` y los demás. Mira en las salas del juego cómo se usa cada
  uno.
- `at` es su lugar, en píxeles desde la esquina superior izquierda de la sala. Todo lo demás es un ajuste suyo.
- `present_when` es una [condición](#condiciones): la cosa solo está cuando se cumple.

**Para cambiar una sala,** da el mismo archivo solo con lo que cambia. Un nombre nuevo añade una cosa, un ajuste la cambia, y
`null` la quita:

```json
// rooms/crateria/landing_site.room
{ "things": {
  "ToCrateriaTube": { "leads_to_room": "rooms/crateria/my_hall.room", "leads_to_exit": "ToLandingSiteFromHall" },
  "Guard": { "definition": "enemies/tough_multiviola.json", "at": [1400, 1100] }
} }
```

**Los nombres son de todo el mundo del juego.** El nombre de un punto de entrada, y aquello como lo que se recuerda una cosa
(`remembered_as`: un objeto cogido, una puerta abierta), son de una sola cosa en todo el mundo. Una salida lleva a otra que
exista.

### Editar salas en Godot

Las salas se abren como escenas en el editor de Godot, donde ves y mueves lo que hay en ellas.

Necesitas:

1. Este repositorio, preparado como dice [su guía](../godot/README.md) (en inglés): Godot 4.7.2 en su versión .NET, el SDK de
   .NET, y los recursos hechos con tu propia ROM.
2. El proyecto abierto en Godot y compilado una vez. El complemento **Rooms** ya está activado.

Después, en el menú **Project > Tools**:

- **Rooms: edit a mod's...** pide la carpeta de tu mod, o la de una de sus opciones. Desde entonces las salas se abren con tu
  mod puesto encima, y guardar una escribe en esa carpeta solo lo que cambia. Una sala que solo tiene tu mod se guarda entera.
- **Rooms: open by name...** abre una sala por su ruta, como `rooms/crateria/landing_site.room`. Una sala nueva empieza como un
  archivo escrito a mano: bastan unas líneas para abrirla.
- **Rooms: edit the game's** vuelve a las salas del juego.

Lo que el archivo de una sala no puede guardar, como una luz propia de Godot, se rechaza al guardar, y se nombra.

## Condiciones

Las condiciones dicen cuándo se cumple algo: cuándo está una cosa, cuándo actúa una regla, cuándo se responde una decisión.

```json
{ "fact_recorded": "zebes_awake" }
{ "all": [ { "player_collected": "bombs" }, { "none": [ { "room_has_no_enemies": true } ] } ] }
```

[Cada condición](mod-api/names.md#conditions), con cuándo se cumple, está en la referencia (en inglés). A la que no trata de nada con nombre
se le da `true`, y a `all`, `any` y `none` una lista de condiciones.

## Decisiones: reglas del juego

El juego se hace algunas preguntas sobre sus reglas, cada una con su nombre, y responde que no salvo que un mod responda.
`decisions.json` las responde:

```json
{
  "quick_morph": true,
  "landing_holds_still": { "when": { "player_collected": "gravity_suit" }, "answer": true },
  "backflip": { "code": "code/backflip.luau" }
}
```

[Cada decisión](mod-api/names.md#decisions), con lo que quiere decir que sí, está en la referencia (en inglés).

## Momentos: qué sigue a algo

Una regla dice qué sigue cuando pasa algo. `rules.json` tiene reglas para todas las salas, cada una con su nombre; el archivo de
una sala tiene las de esa sala, en `rules`.

```json
{
  "gate_opens": { "on": "enemy_died", "by": "Guard", "when": { "room_has_no_enemies": true }, "tells": "Gate", "what": "open" }
}
```

Una regla da a qué responde, `on`: [un momento](mod-api/names.md#moments); de quién ha de ser, `by`, y cuándo, `when`, si importa; y lo
que sigue. [Todo lo que puede dar una regla](mod-api/rooms.md#momentrule) está en la referencia (en inglés).

Una regla hace cada cosa que da, en este orden, al momento.

## Dónde empieza una partida nueva

`menus/new_game.json` dice dónde empieza una partida nueva: la sala, `room`, y su punto de entrada, `entry_point`; si antes se
ve la introducción, `opening`; y si se guarda primero, `saved_first`, y se muestra el mapa de dónde se guardó antes de jugar
nada, para un punto de entrada que ese mapa marque. Un mod con un mundo propio empieza en él:

```json
{ "opening": false, "room": "rooms/crateria/my_hall.room", "entry_point": "InMyHall" }
```

## Cifras, y paneles propios en la página del equipo

Las palabras de la pantalla de pausa pueden escribir [las cifras](mod-api/names.md#figures) de la partida hasta entonces, cada
una por su nombre entre llaves: `"my_time": "{play_hours}:{play_minutes}"`, en `languages/`. También las del tiempo del final,
cuyas palabras nombra `cinematics/ending.json`.

Un panel es una imagen, si la quieres, y palabras, puestas en la página del equipo con un nombre tuyo. Los paneles de otros
mods se ponen a su lado:

```json
// pause/pause.json
{ "equipment": { "panels": { "my_time": {
  "x": 160, "y": 47, "picture": "pause/my_box.png",
  "words": [{ "x": 16, "y": 8, "words": "my_time", "lettering": "pause/equipment_figures.json", "centred": false }]
} } } }
```

Los controles de la página, `controls`, van cada uno por el equipo que activa, así que un mod mueve uno por su nombre.

## Código

Lo que los datos no pueden decir, lo puede el código. El código es [Luau](https://luau.org/getstarted), en archivos que acaban en
`.luau`. Un mod que lo tiene dice en su manifiesto para qué versión de lo que el juego ofrece está escrito: `"api": 1`.

Un archivo de código devuelve una tabla de funciones. El juego llama a cada una por su nombre, y la que falte hace lo que hace el
juego:

```lua
--!strict
local Boss = {}

function Boss.on_enter_room(self)
	self.rest = 0
	self:play("flying")
end

function Boss.behave(self)
	if self:move_across(if self:facing() == "left" then -1.5 else 1.5) then
		self:turn_round()
	end
	self.rest += 1
	if self.rest == 90 then
		self.rest = 0
		local x, y = self:position()
		self:fire("flame", x, y, 0, 2)
	end
end

return Boss
```

- `self` es la cosa. Lo que el juego ofrece de ella se llama con dos puntos, `self:position()`. Lo tuyo lo guardas en sus campos,
  `self.rest`.
- Una cosa del juego, como la sala (`self:room()`) o Samus (`self:room():player()`), es siempre la misma cuando la pides otra vez.
  Usar una que ya no está, como un enemigo muerto, es un error.
- El toque de un enemigo hace el `contact_damage` de sus datos, salvo que su código dé `on_touching_player`: entonces hace lo que
  este diga, como `self:strike_player(20)` solo mientras salta.
- `poses` en una definición son formas con nombre, cada una con los `colliders` de esa forma. `self:take_pose("curled")` toma una.
- Un golpe dice de dónde vino: `on_hurt(self, damage, kinds, from_x, from_y, part)`. Ambos son nil si no vino de ningún lugar.
- Lo que dispara tu enemigo nunca se rechaza. Los enemigos del juego comparten 18 lugares en una sala para lo que lanzan; los tuyos
  no ocupan ninguno.
- Las distancias van en píxeles y los tiempos en actualizaciones, sesenta por segundo. Hacia la derecha y hacia abajo es más.

**[La referencia](mod-api/README.md)** (en inglés) tiene cada función que el juego ofrece y pide, cada archivo y valor, y cada nombre. Para un editor que
compruebe Luau, sus tipos están en [`mod-api/rebirth.d.luau`](mod-api/rebirth.d.luau).

### Dónde va el código

| Para hacer | Da |
| --- | --- |
| un enemigo, un jefe | una definición con `"scene": "res://engine/mods/scripted_enemy.tscn"` y `"code"`; su energía, reacciones, lo que suelta, animaciones, colisiones y disparos son datos, como los de cualquier enemigo |
| un disparo | `"code"` en el disparo, en lugar de `"scene"` |
| una cosa de una sala | una definición con `"scene": "res://engine/mods/scripted_object.tscn"` y `"code"` |
| una secuencia de una sala | una cosa de `"kind": "scripted_sequence"` con `"code_file"`, a la que un disparador, una regla u otro código dice `start` |
| un estado de Samus | un archivo de código, en el que otro código la pone: `player:enter_state("code/lifted.luau")` |
| una respuesta a una decisión | `{ "code": "..." }` en `decisions.json`: la función con el nombre de la decisión recibe la sala y la respuesta que habría tenido, y devuelve true o false |
| una respuesta a un momento | `"runs"` en una regla: la función `on_` y el nombre del momento recibe la sala y de quién fue |
| una forma de jugar | `modes/<nombre>.json`, `{ "name", "description", "code" }`: se ofrece al empezar una partida, tras la dificultad. [Una forma de jugar](#una-forma-de-jugar) |
| una página propia | `pages/<nombre>.json`, `{ "name", "code" }`: se abre desde la página de tu mod |
| una forma de usar los controles | `controls/<nombre>.json` y su código al lado: [Controles](#controles) |

Los `"numbers"` de una definición son para su código: `self:number("speed")` da uno, y así otra definición puede usar el mismo
código con otros números.

### Una forma de jugar

Una forma de jugar tiene la pantalla desde que se elige hasta que empieza una partida. Su código puede escribir en una pantalla
negra (`self:write`), o añadir filas con el aspecto de los menús del juego como lo hace una página tuya (`self:add_row`,
`self:set_value`, `self:say`, y se le devuelven `on_chosen` y `on_moved_to`), con BACK debajo; `self:words("menu_back")` da las
palabras del juego, o las de tu mod de su carpeta `languages`, en el idioma del jugador.

Puede leer los archivos de datos del contenido como tablas (`self:read_data("mi_forma/ajustes.json")`), el mundo como lo dan sus
salas (`self:world()`: sus salas, salidas, lugares de objetos y tipos de objeto) y el azar de una semilla
(`self:random(semilla):below(6)`). Un trabajo largo es una tarea, que corre fuera del hilo del juego:
`self:run_job(Module.make, ajustes)` ejecuta `Module.make(worker, ajustes)` en un estado del código propio, donde `worker` lee
datos, el mundo y el azar como la forma de jugar, y dice cuánto ha trabajado la tarea (`worker:seconds_spent()`); la forma de
jugar pregunta `job:is_done()` en sus actualizaciones y toma `job:result()`. El juego sigue mientras una tarea trabaja, y salir
de la forma de jugar detiene sus tareas. La función de una tarea es una que su archivo devuelve. Números, booleanos, texto y tablas de ellos pasan a ella y de vuelta.

Empieza su partida con `self:begin_game(room, entry_point, layout)`. La disposición, que puede faltar, dispone el mundo de nuevo:
adónde lleva cada salida, qué hay en cada lugar donde hay un objeto, dónde está cada sala en los mapas, y qué hay en las
salidas, los objetivos y la huida. Es todo lo que el juego lee de ella: el juego nunca llama al código. `self:begin_new_game()`
empieza en cambio el juego mismo, con su introducción. El mod Randomizer del propio proyecto es una.

### Controles

Un esquema de control convierte lo que el jugador pulsa en lo que quiere hacer. Se ofrece junto a CLASSIC y MODERN como STYLE en
AJUSTES, CONTROLS, o, para una pantalla táctil, como SCHEME. Sus datos, `controls/<nombre>.json`, dicen qué entradas tiene, que es a
lo que el jugador asigna botones:

```json
{
  "name": "AIM LOCK",
  "for": "physical",
  "code": "controls/aim_lock.luau",
  "inputs": {
    "left": { "name": "mapping_left" },
    "right": { "name": "mapping_right" },
    "up": { "name": "mapping_up" },
    "aim_lock": { "name": "AIM LOCK", "buttons": ["key:F", "pad:9"] }
  }
}
```

Su código da una función, `step`, que se llama una vez por actualización con lo que hace cada entrada, Samus tal como está, y los
ajustes de los controles del jugador. Devuelve [intenciones](mod-api/names.md#intents):

```lua
--!strict
local Scheme = {}

function Scheme.step(self, inputs, situation, configuration)
	return {
		left = inputs.left,
		right = inputs.right,
		up = inputs.up,
		stand_still = inputs.aim_lock,
	}
end

return Scheme
```

- `inputs.left.held` dice si está pulsada, e `inputs.left.pressed` si se pulsó en esta actualización. Pasa una entrada tal cual, o
  da `true` o `false`. Una intención que no das no se pide.
- `situation` es Samus tal como está: su estado, `state` (`"standing"`, `"crouching"`, `"spin_jumping"` y los demás), `form`, `aim`,
  `facing`, si está en el suelo (`on_ground`), en manos de otro (`in_anothers_hands`) o en carrera a toda velocidad (`boosting`), si
  puede gatear (`may_crawl`), el objeto en la mano (`in_hand`), si gira hacia una pared a su alcance (`spins_toward_wall`), y si el
  juego va como el cartucho (`held_to_cartridge`). `configuration` son los ajustes de los controles del jugador: `control_style`,
  `auto_run`, `moonwalk` y los demás. Di lo que el jugador quiere; el juego lo convierte en lo que hace Samus como hace con sus
  propios esquemas, y ella lo hace.
- Algunas intenciones dicen cómo se juega y no piden nada por sí mismas, como `auto_run`, con la que corre sin pulsar ningún botón,
  y `no_moonwalk`. Da `true` mientras deba ser así. Una que no das es la del jugador: AUTO RUN y MOONWALK.
- Una entrada con el nombre de una del juego (`left`, `jump`, `missile`) empieza en los botones que el jugador tiene para ella. Un
  `name` puede ser el nombre de unas palabras del juego, que están en todos los idiomas, o las palabras mismas.
- Para una pantalla táctil, `"for": "touch"`, no des `buttons`, sino dónde va cada entrada, en `screen`:
  `"jump": { "corner": "bottom_right", "at": { "x": 34, "y": 52 }, "size": 66 }`. Una de `"kind": "stick"` dice cuánto se inclina,
  `inputs.move.x` y `.y`, de -1 a 1. Ahí está cada una al principio: el jugador puede moverla y cambiar su tamaño, en DISPOSICIÓN, en
  la página TÁCTIL.
- Un esquema con entradas llamadas `menu_up`, `menu_down`, `menu_left`, `menu_right`, `confirm` y `cancel`, todas ellas, maneja
  también los menús. Uno sin ninguna deja los menús al juego.
- Las palabras `<objeto>_controls_<nombre>`, como `missile_tank_controls_aim_lock`, dicen en el mensaje de un objeto cómo se usa con
  tu esquema.
- Todo lo de un esquema va en `controls/`, que nada más de tu mod puede usar. No cambia el juego, y TAS SYNC se juega
  con CLASSIC.

El mod GBA del propio proyecto ([`Mods/gba`](../Mods/gba)) es uno completo.

### Sonidos propios

Un sonido es un archivo Ogg Vorbis, `sounds/<nombre>.ogg`, y el código lo hace sonar por ese nombre: `self:sound("my_jump")`. Tus
sonidos distintos suenan a la vez, y el mismo pedido otra vez empieza de nuevo. Callan al pasar una puerta, al pausar el juego o al
mostrarse un mensaje.

Un nombre que empieza por `samus_`, `enemy_` o `room_` es de una de las tres bibliotecas del juego, de cada una de las cuales suena
un solo sonido a la vez, como en el cartucho: uno nuevo corta el anterior.

### Lo que el código no puede hacer

- No llega a archivos, ni a la red, ni al reloj, ni a otro mod. Un archivo puede hacer `require` de otro archivo del código
  de tu mod por su ruta, `require("code/shared.luau")`, que se ejecuta una vez y da a cada archivo que lo pide la misma
  tabla; las cosas del juego trabajan juntas con las palabras que se dicen (`room:tell("Gate", "open")`) y con los hechos.
- El azar es el del juego: `room:random_below(6)`. No está el `math.random` de Luau, para que una grabación repetida sea igual.
- Nada detiene un código que no acaba. Al cabo de un segundo el juego dice qué mod es, y el jugador lo detiene con Escape, el
  Start de un mando o un toque en la pantalla.

## Cuando algo está mal

Un archivo de un mod se lee cuando el juego lo necesita, y el código se ejecuta cuando se llama, así que un error aparece donde
está. El juego se detiene entonces en una pantalla que dice qué mod, qué archivo, qué línea si la hay y qué pasa, con **TITLE** y
**MODS** debajo. El error completo queda en el registro del juego.

**Mientras haces un mod,** inicia el juego con la carpeta de tu mod: `SuperMetroidRebirth.exe --mod="C:\ruta\a\mi-mod"`. Se juega
con él donde está, solo esa vez, y no se instala nada. En la página de tu mod, **READ AGAIN** toma sus archivos como están ahora,
código incluido, sin reiniciar. (Está en el lugar de **UPDATE**, en un mod sin `source`.)

## Partidas guardadas

Una partida guardada no lleva nada de los mods. Se juega con ellos como los tiene la página MODS del jugador: tu mod activado o no, sus
opciones como están ahí, en la versión instalada. Así, una actualización de tu mod llega a todas las partidas, y una partida puede seguir
sin él: la guardada en una sala tuya no se puede jugar hasta que el mod vuelva a estar activado.

## Mods que se necesitan

En el manifiesto, `"requires": { "base-mod": "[1.0.0, 2.0.0)" }` nombra los mods que el tuyo necesita activados, con las versiones
que sirven, y `"conflicts": ["other-mod"]` los que no pueden estar a su lado. Se le dice al jugador, y tu mod queda fuera hasta
que se arregle.
