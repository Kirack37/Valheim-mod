# QuickDeposit (mod para Valheim)

Cuatro ayudas para la base y para recoger botín:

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

La instalación paso a paso está en el [README principal](../README.md#instalación-paso-a-paso).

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

Las flechas, la comida, las pociones, los materiales y los trofeos sí se guardan.

## 2. Comida cocinada automática

Cuando una pieza termina de cocinarse, el mod la guarda en este orden:

1. En un cofre cercano que ya tenga esa comida.
2. Si no hay ninguno con sitio, en el cofre más cercano que tenga un hueco libre (se puede
   desactivar con `UseAnyContainer`).
3. Si no cabe en ningún sitio, se queda en la estación como siempre.

Consejo: mete una pieza de cada comida en tu cofre de comida y todo lo que cocines irá ahí.

Lo que aún se está cocinando y lo que ya se ha quemado no se toca.

## 3. Fabricar con materiales de los cofres

Al usar una mesa de trabajo, forja, caldero, mesa de preparación de comida, etc., el mod cuenta
también los materiales de los cofres que están a menos de **20 m** de ti (configurable hasta
100 m):

- La lista de recetas y las cantidades que ves incluyen lo que hay en esos cofres.
- Al fabricar, primero se gastan los materiales de tu inventario y lo que falte se coge del cofre
  más cercano.
- También funciona al mejorar objetos.

Construir con el martillo, el cultivador o la azada sigue usando solo tu inventario.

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

## Qué cofres se usan

Las funciones de cofres (1, 2 y 3) siguen las mismas reglas que al abrir un cofre a mano:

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
| `DepositKey` | `G + LeftAlt` | Tecla o combinación para guardar. |
| `Range` | `10` | Distancia máxima a los cofres, en metros (1–50). |
| `FillEmptySlots` | `true` | Con `false`, solo se completan los montones que ya hay; no se usan huecos libres. |
| `IgnoreHotbar` | `true` | No guarda lo que está en la barra rápida. |
| `OnlyPlayerBuiltContainers` | `true` | Solo usa cofres construidos por jugadores. Afecta a las tres funciones de cofres. |
| `IncludeCartsAndShips` | `false` | Con `true`, también usa carros y barcos. Afecta a las tres funciones de cofres. |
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
| `Range` | `20` | Distancia máxima desde ti a los cofres, en metros (1–100). |

### `[Harvest]`

| Opción | Por defecto | Qué hace |
| --- | --- | --- |
| `HarvestKey` | `H + LeftAlt` | Tecla o combinación para cosechar y activar el imán. |
| `HarvestPickables` | `true` | Con `false`, la tecla solo activa el imán. |
| `HarvestRange` | `15` | Distancia máxima de lo que se cosecha, en metros (1–50). |
| `ExcludedPickables` | vacío | Lo que nunca se cosecha. Ejemplo: `Pickable_Stone,Pickable_Branch`. |
| `MagnetRange` | `20` | Distancia desde la que el imán atrae objetos, en metros (2–50). |
| `MagnetDuration` | `10` | Segundos que dura el imán (1–120). |

## Multijugador

- **Cosecha e imán:** solo afecta a tu cliente; los demás no necesitan el mod.
- **Guardar y fabricar:** solo hace falta que tenga el mod quien lo usa. El mod se hace
  "dueño" del cofre en la red antes de tocarlo y relee su contenido, como al abrirlo a mano.
- **Comida cocinada:** de cada estación de cocina "se encarga" un solo jugador, normalmente el que
  está más cerca. Solo funciona si ese jugador tiene el mod.

## Si algo no funciona

Cada función se aplica por separado: si una actualización del juego rompe una, las demás siguen
funcionando. El motivo aparece en `BepInEx/LogOutput.log`, en una línea que empieza por
`Could not apply`.

## Compilar desde el código

Ver [Instalación paso a paso](../README.md#instalación-paso-a-paso) en el README principal. La
DLL queda en `QuickDeposit/bin/Release/QuickDeposit.dll` y, si se encuentra BepInEx, también se
copia sola a `BepInEx/plugins/QuickDeposit/`.

## Estructura del código

- `Plugin.cs`: plugin de BepInEx, configuración, teclas y aplicación de los parches.
- `ContainerTracker.cs`: lleva la cuenta de los cofres cargados en el mundo.
- `NearbyContainers.cs`: busca los cofres que puedes usar y mete o saca objetos de ellos de forma
  segura en multijugador.
- `Depositor.cs`: la tecla de guardar.
- `CookedFoodCollector.cs`: guarda la comida en cuanto termina de cocinarse.
- `CraftFromContainers.cs`: hace que las mesas de fabricación cuenten y gasten materiales de los
  cofres.
- `PickableTracker.cs`: lleva la cuenta de lo que se puede recoger (cultivos, bayas, setas…).
- `Harvester.cs`: la tecla de cosecha y el imán.
