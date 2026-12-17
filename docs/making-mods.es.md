# Cómo se hacen los mods

[English](making-mods.md) · **Español**

Aquí se empieza. Esta guía dice qué es un mod, hace uno pequeño desde cero y muestra dónde se cuenta todo lo demás.
Necesita la versión 2.1.0 del juego o una posterior.

## Qué es un mod

Un mod es una carpeta de archivos puestos sobre los del juego. El propio juego está hecho de archivos así, y un mod llega a todo lo
que hace el juego por las mismas cinco cosas (la referencia está en inglés):

| | Qué es | Dónde |
| --- | --- | --- |
| **Definición** | Un archivo de datos que dice qué es una cosa: un enemigo, un objeto, un bloque, un arma | [Los archivos de datos](mod-api/data.md) |
| **Colocación** | Qué hay en cada lugar de una sala | [Las salas](mod-api/rooms.md) |
| **Habilidad** | Lo que un equipo permite hacer a Samus | [Los nombres](mod-api/names.md#abilities) |
| **Decisión** | Una regla del juego, como pregunta que un mod puede responder | [Los nombres](mod-api/names.md#decisions) |
| **Momento** | Algo ha pasado, y una regla dice qué sigue | [Los nombres](mod-api/names.md#moments) |

Donde los datos no pueden decir lo que quieres, puede el **código**: [Luau](https://luau.org/getstarted), un lenguaje pequeño muy
parecido a Lua. El código se conecta a esas mismas cinco cosas.

**Prueba primero con datos.** Es más corto, y no puede fallar durante el juego.

## Antes de empezar

- El juego, versión 2.1.0 o posterior, iniciado una vez para que se hagan sus recursos. Están en la carpeta `assets`, junto a él:
  JSON, PNG y OGG normales. Todo lo que quieras cambiar o copiar está ahí para leerlo.
- Un editor de texto. A uno que compruebe Luau se le pueden dar [los tipos](mod-api/rebirth.d.luau).

## Tu primer mod

Pone un enemigo nuevo en el lugar de aterrizaje: camina hacia Samus, salta, y solo hace daño mientras salta.

### 1. El manifiesto

Haz una carpeta llamada `hopper` y, en ella, `mod.json`, que dice qué es el mod:

```json
// mod.json
{
  "id": "hopper",
  "name": "Hopper",
  "version": "1.0.0",
  "description": "A new enemy at the Landing Site.",
  "game_versions": "2.1.0-unstable",
  "api": 1
}
```

`api` es para un mod con código. Cada uno de los demás archivos está en la ruta en que el juego lo lee.

### 2. El enemigo, como datos

Lo más rápido para un enemigo nuevo es hacerlo a partir de uno que ya existe y escribir solo lo distinto:

```json
// enemies/hopper.json
{
  "made_from": "enemies/boyon.json",
  "scene": "res://engine/mods/scripted_enemy.tscn",
  "code": "code/hopper.luau",
  "health": 40,
  "numbers": { "speed": 0.75, "hop": 4, "damage": 10 }
}
```

`made_from` le da las imágenes del Boyon, sus reacciones a cada arma y lo que suelta. La `scene` es la de un enemigo cuyo
comportamiento es código, y `numbers` son números para que ese código los pida.

### 3. Dónde está

El archivo de una sala en un mod da solo lo que añade o cambia:

```json
// rooms/crateria/landing_site.room
{
  "things": {
    "Hopper": { "definition": "enemies/hopper.json", "at": [900, 1100] }
  }
}
```

Su lugar va en píxeles desde la esquina superior izquierda de la sala, aquí a la izquierda de la nave de Samus. Un enemigo despierta
cuando aparece a la vista.

### 4. Su comportamiento, como código

```lua
-- code/hopper.luau
--!strict
local Hopper = {}

-- El juego llama a esto una vez, cuando el enemigo entra en su sala.
function Hopper.on_enter_room(self)
	self.down = 0
	self.rest = 60
	self.hopping = false
	self:play("idle")
end

-- Y a esto en cada actualización, sesenta veces por segundo.
function Hopper.behave(self)
	local way = if self:toward_player() == "left" then -1 else 1
	if self:is_on_ground() and not self.hopping then
		self:walk(way * self:number("speed"))
		self.rest -= 1
		if self.rest <= 0 then
			self.hopping = true
			self.down = -self:number("hop")
			self:play("bouncing")
		end
		return
	end
	self.down = math.min(self.down + 0.1875, 4)
	self:move_across(way)
	if self:move_down(self.down) and self.down > 0 then
		self.hopping = false
		self.down = 0
		self.rest = 60
		self:play("idle")
	end
end

-- Lo que hace su toque. Sin esto haría el contact_damage de sus datos.
function Hopper.on_touching_player(self, _part)
	if self.hopping then
		self:strike_player(self:number("damage"))
	end
end

return Hopper
```

- Un archivo de código devuelve una tabla de funciones. El juego llama a cada una por su nombre, y hace lo de siempre con la que no
  pongas. [La referencia](mod-api/reference.md#scripted_enemy) las tiene todas.
- `self` es el enemigo. Lo que ofrece el juego se llama con dos puntos, `self:walk(1)`; lo tuyo se guarda en sus campos,
  `self.rest`.

### 5. Juégalo

Inicia el juego con tu carpeta. No se instala nada:

```
SuperMetroidRebirth.exe --mod="C:\ruta\a\hopper"
```

Empieza una partida **nueva**, porque una guardada se juega exactamente con los mods con los que empezó, y ahí está, en el lugar de
aterrizaje.

## Mientras trabajas

- **Cambia un archivo y míralo.** En la página **MODS** de los ajustes del título, **READ AGAIN** de tu mod toma los archivos como están ahora, sin
  reiniciar.
- **Cuando algo está mal,** el juego dice qué mod, qué archivo, qué línea y qué pasa. Lee el mod entero antes de jugarlo: cada
  archivo, cada nombre que da, todo el código.
- **Nada de lo que alcanza está oculto.** [La referencia](mod-api/README.md) se escribe a partir del propio juego, y el juego no se
  puede compilar con algo de ella sin explicar.

## Adónde ir desde aquí

| Para | Mira |
| --- | --- |
| añadir objetos, salas, reglas, sonidos, una forma de jugar, una página propia | [Añadir al juego](modding-new-things.es.md) |
| cambiar lo que hay: imágenes, música, palabras, valores | [Hacer mods](modding.es.md) |
| darle opciones, vistas previas y etiquetas, y publicarlo | [Hacer mods](modding.es.md) |
| buscar una función, un archivo, un ajuste o un nombre | [La referencia](mod-api/README.md) |
| leer un mod que hace cada cosa | [El mod Example](../Mods/example/1.1.0) |
