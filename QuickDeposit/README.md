# QuickDeposit (mod para Valheim)

Seis ayudas para la base, los cofres y el botín:

1. **Guardar con una tecla:** pulsa **Alt izquierdo + G** y lo que llevas encima se guarda en
   los cofres cercanos que ya tienen ese objeto.
2. **La comida cocinada se guarda sola:** cuando algo termina de hacerse en una estación de
   cocina (ganchos de carne o pescado, parrilla) o en el horno, pasa a un cofre cercano antes de
   quemarse.
3. **Fabricar con lo que hay en los cofres:** las mesas de trabajo, la forja, el caldero, la mesa
   de preparación de comida… usan también los materiales de los cofres que tienes alrededor, en
   un radio configurable.
4. **Cosecha e imán:** pulsa **Alt izquierdo + H** y todo lo que esté listo para recoger a tu
   alrededor suelta sus objetos al suelo; después, durante unos segundos, un imán atrae hacia ti
   todo lo que hay tirado cerca, incluido el botín de los bichos.
5. **Ordenar:** pulsa **Alt izquierdo + O** y se ordenan el cofre que tienes abierto y tu
   inventario, juntando los montones a medias.
6. **Buscador de cofres:** pulsa **Alt izquierdo + B**, escribe lo que buscas (en español, con o
   sin tildes) y te dice cuántos hay y en qué cofres; esos cofres se iluminan y se marcan en el mapa.

La instalación está en el [README principal](../README.md#instalación).

## 1. Guardar con una tecla

Ejemplo: llevas madera, piedra y tu hacha. Tienes un cofre con madera y otro con piedra a pocos
metros. Pulsas Alt izquierdo + G: la madera va al cofre de la madera, la piedra al de la piedra y
el hacha se queda contigo.

- Solo se usan los cofres que están a menos de **10 m** y que **ya tienen** ese objeto.
- Primero se completan los montones que ya hay en el cofre; después se usan sus huecos libres.
- Los cofres más cercanos se llenan antes.

**Nunca se guardan:**

- Armas: de una y dos manos, arcos, ballestas, escudos y antorchas.
- Herramientas: hacha, pico, martillo, azada, cultivador…
- Armaduras y equipo: casco, pecho, piernas, capa, cinturón, amuletos…
- Lo que llevas equipado.
- Lo que está en la barra rápida (la primera fila del inventario), salvo que lo cambies en la
  configuración.
- La comida, los hidromieles y las pociones, estén donde estén, salvo que lo cambies en la
  configuración (`IgnoreConsumables`).

Las flechas, los materiales y los trofeos sí se guardan.

## 2. Comida cocinada automática

Cuando una pieza termina de cocinarse, el mod la guarda en este orden:

1. En un cofre cercano que ya tenga esa comida.
2. Si no hay ninguno con sitio, en el cofre más cercano que tenga un hueco libre (se puede
   desactivar con `UseAnyContainer`).
3. Si no cabe en ningún sitio, se queda en la estación como siempre.

Consejo: mete una pieza de cada comida en tu cofre de comida y todo lo que cocines irá ahí.

Lo que aún se está cocinando y lo que ya se ha quemado no se toca.

## 3. Fabricar y construir con materiales de los cofres

Al usar una mesa de trabajo, forja, caldero, mesa de preparación de comida, etc., el mod cuenta
también los materiales de los cofres que están a menos de **20 m** de ti (configurable hasta
100 m):

- La lista de recetas y las cantidades que ves incluyen lo que hay en esos cofres.
- Al fabricar, primero se gastan los materiales de tu inventario y lo que falte se coge del cofre
  más cercano.
- También funciona al mejorar objetos.

**Construir con el martillo** (y el cultivador o la azada) también usa los cofres en la misma
distancia:

- En el menú del martillo, las piezas que puedes construir y las cantidades «tienes / necesitas»
  incluyen lo que hay en los cofres.
- Al colocar una pieza, primero se gasta tu inventario y lo que falte se coge del cofre más
  cercano.
- La distancia se mide desde donde estás tú, no desde la mesa de trabajo.

Si usas Valheim Plus, desactiva su `[CraftFromChest]`: hace lo mismo (con un máximo de 50 m) y,
con los dos a la vez, los materiales de los cofres se contarían dos veces.

## 4. Cosecha e imán

Al pulsar Alt izquierdo + H:

1. **Cosecha** todo lo que esté listo a menos de **15 m**, igual que si lo recogieras a mano:
   cultivos (zanahorias, nabos, cebada, lino…), bayas, setas, cardos, pedernal, piedras, ramas…
   No toca lo que ya está recogido ni lo que está en zonas protegidas por guardas a las que no
   tienes acceso.
2. **Activa el imán** durante **10 s**: todo lo que esté tirado a menos de **20 m** vuela hacia
   ti, tanto lo que acabas de cosechar como el botín de los bichos. Si vuelves a pulsar la tecla
   con el imán activo, se alarga.

El imán usa la recogida automática del propio juego, así que respeta el peso que puedes cargar y
el espacio del inventario. Si tienes desactivada la recogida automática del juego, el imán no
atrae nada.

Ojo: los cultivos plantados hay que volver a plantarlos, igual que al recogerlos a mano. Si no
quieres que coja piedras o ramas, añádelas a `ExcludedPickables`.

**Los adornos no se tocan.** Con lo que hayas plantado a mano (con mods como PlantEverything):

- **Arbustos de bayas y setas:** se cosechan si están plantados **en bloque** (un cuadrado, dos o
  más filas: un huerto). Si están **solos o en una sola fila** (recta o curva, como un borde de
  camino), son adorno y no se tocan. En la esquina de un borde en forma de L puede cosecharse
  alguna planta suelta.
- **Todo lo demás plantado a mano** (dientes de león, flores, cardos…): nunca se cosecha.
- **Los cultivos que crecen de semillas** (zanahorias, nabos, cebada…): se cosechan siempre.

Si quieres que coseche todo lo plantado a mano, pon `IgnorePlayerPlaced = false`.

## 5. Ordenar

Al pulsar Alt izquierdo + O:

- Se ordena el **cofre que tienes abierto** y tu **inventario** (menos la barra rápida, la primera
  fila).
- Los montones a medias del mismo objeto se juntan (por ejemplo, 30 + 40 de madera pasan a 50 + 20).
- El orden es: materiales, comida, pescado, munición, trofeos, varios, y después armas,
  herramientas y armaduras. Dentro de cada grupo, por orden alfabético (con el nombre en tu
  idioma), luego por calidad (mejor primero) y luego por cantidad (montón más grande primero).
- **En tu inventario se respeta tu colocación:** por defecto, el equipo (armas, escudos,
  herramientas, armaduras, capas…) y la comida, los hidromieles y las pociones **no se mueven**
  de su casilla. El resto se ordena en las casillas libres que quedan alrededor, de arriba
  abajo y de izquierda a derecha. Qué se queda quieto se elige en `KeepInPlace`.
- En los cofres se ordena todo.
- Lo que llevas equipado no se junta con otros montones (las flechas que usas siguen siendo las
  mismas).

Si no tienes ningún cofre abierto, solo se ordena tu inventario.

## 6. Buscador de cofres

1. Pulsa **Alt izquierdo + B**. Se abre un cuadro de texto.
2. Escribe lo que buscas, o solo una parte: `madera`, `hierro`, `carne`… Da igual mayúsculas o
   tildes (`tunica` encuentra "Túnica"). Pulsa Enter.
3. Verás un mensaje con **cuántos hay en total y en cuántos cofres**, y a qué distancia y en qué
   dirección está el más cercano. Si la palabra coincide con varios objetos (por ejemplo `carne`),
   también te dice cuántos hay de cada uno.
4. Los cofres que lo tienen **se iluminan** y quedan **marcados en el mapa** con el nombre y la
   cantidad durante **60 s**. Una búsqueda nueva borra las marcas de la anterior.

Busca en los cofres cargados a tu alrededor, unos **100 m**, que normalmente es toda la base. Los
cofres de otra base lejana no están cargados mientras no estés cerca, así que ahí no busca.

## Qué cofres se usan

Las funciones de cofres (1, 2, 3 y 6) siguen las mismas reglas que al abrir un cofre a mano:

- No se usan cofres privados de otros jugadores ni cofres dentro de guardas a las que no tienes
  acceso.
- No se toca un cofre que otro jugador tiene abierto en ese momento.
- Por defecto se ignoran las tumbas, los cofres de mazmorras y del mundo, los carros y los barcos
  (se puede cambiar en la configuración).

## Configuración

Todas las opciones están en `BepInEx/config/kirack37.QuickDeposit.cfg`, que se crea la primera
vez que arrancas el juego con el mod. Los cambios se aplican al volver a entrar en el mundo.

### `[General]`

| Opción | Por defecto | Qué hace |
| --- | --- | --- |
| `DepositKey` | `G + LeftAlt` | Tecla o combinación para guardar. Ojo: en Valheim 1.0 la **G** abre la rueda de acciones rápidas, así que Alt + G también la abre. Cambia aquí la tecla (por ejemplo `J + LeftAlt`) o cambia la de la rueda en Ajustes → Controles. |
| `Range` | `10` | Distancia máxima a los cofres, en metros (1–50). |
| `FillEmptySlots` | `true` | Con `false`, solo se completan los montones que ya hay; no se usan huecos libres. |
| `IgnoreHotbar` | `true` | No guarda lo que está en la barra rápida. |
| `IgnoreConsumables` | `true` | No guarda comida, hidromieles ni pociones, estén donde estén. |
| `OnlyPlayerBuiltContainers` | `true` | Solo usa cofres construidos por jugadores. Afecta a todas las funciones de cofres. |
| `IncludeCartsAndShips` | `false` | Con `true`, también usa carros y barcos. Afecta a todas las funciones de cofres. |
| `ExcludedItems` | vacío | Objetos que nunca se guardan, por nombre interno y separados por comas. Ejemplo: `Coins,Resin`. |

Las teclas usan los nombres de Unity: `LeftAlt`, `RightAlt`, `LeftControl`, `LeftShift`,
`Mouse3`… Por ejemplo, `G + LeftControl` o `F5`.

### `[CookedFood]`

| Opción | Por defecto | Qué hace |
| --- | --- | --- |
| `AutoStore` | `true` | Guarda sola la comida que termina de cocinarse. |
| `Range` | `10` | Distancia máxima desde la estación u horno a los cofres, en metros (1–50). |
| `UseAnyContainer` | `true` | Si ningún cofre con esa comida tiene sitio, usa cualquier cofre con hueco. |

### `[CraftFromContainers]`

| Opción | Por defecto | Qué hace |
| --- | --- | --- |
| `Enabled` | `true` | Las mesas de fabricación usan materiales de los cofres cercanos. |
| `UseForBuilding` | `true` | Construir con el martillo usa materiales de los cofres cercanos. Funciona aunque `Enabled` esté en `false`. |
| `Range` | `20` | Distancia máxima desde ti a los cofres, en metros (1–100). Vale para fabricar y para construir. |

### `[Harvest]`

| Opción | Por defecto | Qué hace |
| --- | --- | --- |
| `HarvestKey` | `H + LeftAlt` | Tecla o combinación para cosechar y activar el imán. |
| `HarvestPickables` | `true` | Con `false`, la tecla solo activa el imán. |
| `HarvestRange` | `15` | Distancia máxima de lo que se cosecha, en metros (1–50). |
| `ExcludedPickables` | vacío | Lo que nunca se cosecha. Ejemplo: `Pickable_Stone,Pickable_Branch`. |
| `IgnorePlayerPlaced` | `true` | No cosecha lo que un jugador ha plantado a mano como adorno, salvo lo de `PatchKinds` plantado en bloque. Los cultivos de semillas se cosechan igual. |
| `PatchKinds` | `berry,mushroom` | Trozos de nombre de lo plantado a mano que sí se cosecha cuando está en bloque (arbustos de bayas y setas). |
| `PatchRadius` | `3` | Distancia en metros a la que se miran las plantas vecinas para saber si es un bloque o una fila. Súbelo si plantas muy separado. |
| `MagnetRange` | `20` | Distancia desde la que el imán atrae objetos, en metros (2–50). |
| `MagnetDuration` | `10` | Segundos que dura el imán (1–120). |

### `[Sort]`

| Opción | Por defecto | Qué hace |
| --- | --- | --- |
| `SortKey` | `O + LeftAlt` | Tecla o combinación para ordenar. |
| `SortPlayerInventory` | `true` | Ordena también tu inventario. |
| `SortHotbar` | `false` | Con `true`, también ordena la barra rápida. |
| `KeepInPlace` | `Equipment,Consumables` | Tipos de objeto que nunca se mueven en tu inventario, separados por comas: `Equipment` (armas, escudos, herramientas, armaduras, capas, cinturones…), `Consumables` (comida, hidromieles, pociones), `Ammo`, `Materials`, `Fish`, `Trophies`, `Misc`. Vacío = se ordena todo. |

### `[Search]`

| Opción | Por defecto | Qué hace |
| --- | --- | --- |
| `SearchKey` | `B + LeftAlt` | Tecla o combinación que abre el buscador. |
| `Range` | `100` | Distancia máxima a los cofres en los que se busca, en metros (5–300). |
| `MarkSeconds` | `60` | Segundos que los cofres encontrados quedan iluminados y marcados en el mapa (5–600). |

## Multijugador

- **Cosecha e imán, ordenar y buscar:** funcionan en tu juego; los demás no necesitan el mod.
  Las marcas del mapa y la luz de los cofres solo las ves tú.
- **Guardar y fabricar:** solo hace falta que tenga el mod quien lo usa. El mod se hace
  "dueño" del cofre en la red antes de tocarlo y relee su contenido, como al abrirlo a mano.
- **Comida cocinada:** de cada estación de cocina "se encarga" un solo jugador, normalmente el que
  está más cerca. Solo funciona si ese jugador tiene el mod.

## Si algo no funciona

Cada función se aplica por separado: si una actualización del juego rompe una, las demás siguen
funcionando. El motivo aparece en `BepInEx/LogOutput.log`, en una línea que empieza por
`Could not apply`.

## Compilar desde el código

Ver [Compilar tú mismo](../README.md#compilar-tú-mismo-opcional) en el README principal. La
DLL queda en `QuickDeposit/bin/Release/QuickDeposit.dll` y, si se encuentra BepInEx, también se
copia sola a `BepInEx/plugins/QuickDeposit/`.

## Estructura del código

- `Plugin.cs`: plugin de BepInEx, configuración, teclas y aplicación de los parches.
- `ContainerTracker.cs`: lleva la cuenta de los cofres cargados en el mundo.
- `NearbyContainers.cs`: busca los cofres que puedes usar y mete o saca objetos de ellos de forma
  segura en multijugador.
- `Depositor.cs`: la tecla de guardar.
- `CookedFoodCollector.cs`: guarda la comida en cuanto termina de cocinarse.
- `CraftFromContainers.cs`: hace que las mesas de fabricación y el martillo cuenten y gasten
  materiales de los cofres.
- `PickableTracker.cs`: lleva la cuenta de lo que se puede recoger (cultivos, bayas, setas…).
- `Harvester.cs`: la tecla de cosecha y el imán.
- `Sorter.cs`: la tecla de ordenar.
- `ItemSearch.cs`: el buscador, la luz de los cofres encontrados y las marcas del mapa.
