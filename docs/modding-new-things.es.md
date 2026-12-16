# Añadir cosas al juego

[English](modding-new-things.md) · **Español**

[Crear mods](modding.es.md) explica qué es un mod, cómo se ponen sus archivos sobre los del juego y cómo se publica. Esta guía
trata de lo que un mod añade: enemigos, objetos, salas, reglas y código. Necesita la versión 2.1.0 del juego o una posterior.

El mod **Example** del propio proyecto ([`Mods/example/1.1.0`](../Mods/example/1.1.0)) hace cada una de las cosas de esta guía,
con comentarios (en inglés). Su carpeta es el mejor punto de partida.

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

| Habilidad | Qué hace |
| --- | --- |
| `morph`, `lay_bombs`, `jump_in_ball` | Se hace bola, pone bombas en ella, salta en ella. |
| `high_jump`, `space_jump`, `speed_boost`, `screw_attack` | Salta más alto; vuelve a saltar en el aire; la carrera llega al impulso y al shinespark; su giro golpea. |
| `grapple`, `xray` | Con lo que la concede en la mano, se engancha, o ve a través de la sala. |
| `charge_shots`, `ice_shots`, `wave_shots`, `spazer_shots`, `plasma_shots`, `hyper_shots` | Su rayo se carga, congela, atraviesa paredes, es triple, atraviesa lo que mata, es el rayo hiper. |
| `heat_protection`, `lava_protection`, `free_in_liquid` | El calor o la lava no le hacen daño; los líquidos y las arenas movedizas no la frenan. |
| `varia_armour`, `gravity_armour`, `drain_protection` | Lo que le hace daño le hace menos, según cada traje; lo que le quita energía se la quita a la mitad de ritmo. |
| `suited`, `varia_look`, `gravity_look` | Lleva un traje sobre el suyo; con los colores de cuál se la ve. |
| `auto_reserves` | Las reservas la llenan cuando se queda sin energía. |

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
exista. El juego lo comprueba antes de jugar.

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

| Condición | Se cumple cuando |
| --- | --- |
| `fact_recorded` | el hecho está anotado en la partida: un jefe vencido, un objeto cogido, lo que anote una regla o el código |
| `player_collected` | Samus tiene el equipo |
| `player_carries` | Samus puede llevar de esa cantidad, como `power_bombs` |
| `item_taken` | se ha cogido un objeto en esta sala desde que entró |
| `room_has_no_enemies`, `enemies_killed` | no queda ningún enemigo en la sala; se han matado al menos tantos en ella |
| `placed_thing_gone`, `enemy_hurt` | la cosa de la sala con ese nombre está muerta o abierta; el enemigo ha sido herido |
| `entered_at`, `player_is_above` | se entró en la sala por ahí; está por encima de esa altura |
| `all`, `any`, `none` | se cumplen todas, alguna o ninguna de una lista de condiciones |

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

| Decisión | Sí quiere decir |
| --- | --- |
| `landing_holds_still` | Un aterrizaje con velocidad la deja quieta mientras se asienta. |
| `fall_keeps_speed_off_floor` | Al salir de un suelo andando o rodando conserva la velocidad vertical que tenía. |
| `rolling_builds_dash` | La bola acumula la carrera como al correr, donde puede saltar. |
| `low_form_falls_as_jump` | La bola cae como se mueve en un salto propio, donde puede saltar. |
| `jump_gathers_unheard` | Un salto que se prepara no atiende a nada hasta su última actualización. |
| `wall_jump_steered` | Un salto de pared se dirige como cualquier salto. |
| `wall_jump_strikes_at_once` | Un salto de pared golpea con el ataque espiral o un giro cargado desde el principio. |
| `safety_outlasts_attack` | La protección que deja una herida dura más que un ataque de su cuerpo. |
| `heavy_spikes_hurt_unpowered` | Los pinchos pesados de la Nave Abandonada hieren antes de que vuelva la energía. |
| `boost_paced_by_stage` | El paso del impulso es el de su fase. |
| `boost_outlasts_spin_turn` | Su impulso dura más que su inercia cuando un giro la hace volverse. |
| `quick_morph` | Cancelar objeto y abajo, juntos, la hacen bola. |
| `backflip` | Agachada y apuntando arriba, correr y saltar la lanzan hacia atrás. |
| `damage_boost_lifts` | Un impulso por daño la eleva. |
| `respin` | Pulsar salto de nuevo en una caída la hace girar. |
| `jump_adds_half_dash` | Un salto con el acelerador suma la mitad de su carrera. |
| `spark_launched_as_held` | Un shinespark sale hacia donde se mantiene la dirección. |
| `spark_runs_on_from_slopes` | Un shinespark que sube a una cuesta en su dirección pasa a carrera con todo el impulso. |
| `spark_costs_nothing` | Un shinespark no cuesta energía. |
| `spark_crash_draws_in` | El choque de un shinespark recoge sus ecos al momento. |
| `spin_free_in_liquid` | Un giro bajo un líquido vuelve a saltar y golpea como fuera de él. |
| `grapple_lets_go_spinning` | Al soltarse del gancho sale girando. |
| `instant_bomb` | Una bomba puesta en el suelo con abajo mantenido estalla al momento. |
| `super_missile_recoil` | Un Súper Misil disparado hacia abajo en el aire la lanza hacia arriba. |
| `draygon_lets_go_in_damage_boost` | Draygon la suelta en un impulso por daño. |
| `passes_frozen_enemies` | Con el impulso, el shinespark o el ataque espiral atraviesa a un enemigo congelado. |

## Momentos: qué sigue a algo

Una regla dice qué sigue cuando pasa algo. `rules.json` tiene reglas para todas las salas, cada una con su nombre; el archivo de
una sala tiene las de esa sala, en `rules`.

```json
{
  "gate_opens": { "on": "enemy_died", "by": "Guard", "when": { "room_has_no_enemies": true }, "tells": "Gate", "what": "open" }
}
```

| | |
| --- | --- |
| `on` | `room_entered` (se entra en la sala), `enemy_died` (muere un enemigo), `item_collected` (se coge un objeto), `player_hurt` (hieren a Samus) o `cue_reached` (una animación llega a una señal) |
| `by` | de quién ha de ser: un enemigo por su nombre en la sala o su definición, un objeto por cómo se recuerda su lugar o su definición, un punto de entrada, una señal. Si falta, de cualquiera. |
| `when` | una [condición](#condiciones) |
| `records` | hechos que anotar, que la partida guardada conserva |
| `applies_patch` | un parche del trazado de la sala que poner |
| `spawns`, `spawns_at` | un enemigo que traer, por su definición, y dónde |
| `tells`, `what` | una cosa de la sala a la que decir una palabra, y la palabra: a una compuerta, `open`; a una secuencia, `start` |
| `plays` | un sonido que hacer oír |
| `shows` | un mensaje que mostrar |
| `runs` | un archivo de código que ejecutar |

Una regla hace cada cosa que da, en este orden, al momento.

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

**[La referencia](mod-api/reference.md)** (en inglés) da cada función que el juego ofrece y cada una que pide. Para un editor que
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
| una forma de jugar | `modes/<nombre>.json`, `{ "name", "description", "code" }`: se ofrece al empezar una partida, tras la dificultad |
| una página propia | `pages/<nombre>.json`, `{ "name", "code" }`: se abre desde la página de tu mod |

Los `"numbers"` de una definición son para su código: `self:number("speed")` da uno, y así otra definición puede usar el mismo
código con otros números.

### Sonidos propios

Un sonido es un archivo Ogg Vorbis, `sounds/<nombre>.ogg`, y el código lo hace sonar por ese nombre: `self:sound("my_jump")`. Tus
sonidos distintos suenan a la vez, y el mismo pedido otra vez empieza de nuevo. Callan al pasar una puerta, al pausar el juego o al
mostrarse un mensaje.

Un nombre que empieza por `samus_`, `enemy_` o `room_` es de una de las tres bibliotecas del juego, de cada una de las cuales suena
un solo sonido a la vez, como en el cartucho: uno nuevo corta el anterior.

### Lo que el código no puede hacer

- No llega a archivos, ni a la red, ni al reloj, ni a otro mod. Tampoco hay `require`: cada archivo va solo, y las cosas
  trabajan juntas con las palabras que se dicen (`room:tell("Gate", "open")`) y con los hechos.
- El azar es el del juego: `room:random_below(6)`. No está el `math.random` de Luau, para que una grabación repetida sea igual.
- Nada detiene un código que no acaba. Al cabo de un segundo el juego dice qué mod es, y el jugador lo detiene con Escape, el
  Start de un mando o un toque en la pantalla.

## Cuando algo está mal

Un mod se lee entero al instalarlo, y cada vez que cambian los mods activados: cada archivo de datos, cada archivo que uno
nombra, todo el código, y las salas encajadas en el mundo. Si algo está mal, el juego dice qué mod, qué archivo, qué línea y qué
pasa, deja fuera el mod y sigue sin él. Un error del código durante el juego lo detiene en la misma pantalla, con **TITLE** y
**MODS** debajo. El error completo queda en el registro del juego.

**Mientras haces un mod,** inicia el juego con la carpeta de tu mod: `SuperMetroidRebirth.exe --mod="C:\ruta\a\mi-mod"`. Se juega
con él donde está, solo esa vez, y no se instala nada. En la página de tu mod, **READ AGAIN** toma sus archivos como están ahora,
código incluido, sin reiniciar. (Está en el lugar de **UPDATE**, en un mod sin `source`.) Una partida guardada se juega exactamente
con los archivos con los que empezó, así que tras un cambio empieza una nueva; la que empezó así no se juega sin el mod.

## Partidas guardadas

Una partida guardada se juega exactamente con los mods que cambian el juego con los que empezó: las mismas versiones, con las
mismas opciones. Si el jugador actualiza, desactiva o desinstala uno, el juego conserva la versión antigua para las partidas que
la necesitan. Por eso **una actualización de tu mod llega solo a las partidas nuevas**. Los mods que son solo de aspecto o sonido
siguen la página MODS.

## Mods que se necesitan

En el manifiesto, `"requires": { "base-mod": "[1.0.0, 2.0.0)" }` nombra los mods que el tuyo necesita activados, con las versiones
que sirven, y `"conflicts": ["other-mod"]` los que no pueden estar a su lado. Se le dice al jugador, y tu mod queda fuera hasta
que se arregle.
