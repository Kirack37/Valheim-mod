# VoltureTaming: cría y doma de buicanes y alces (mod para Valheim)

En el juego normal, los buicanes (los buitres de las Tierras de Ceniza) no se pueden domar y
sus huevos solo sirven para cocinar. Con este mod:

1. **Los huevos de buicán eclosionan.** Deja un huevo en el suelo junto a un fuego y, pasado un
   rato, sale un buicán ya domado.
2. **Los buicanes salvajes se pueden domar** dándoles de comer, como a los lobos.
3. **Los buicanes domados ponen huevos**, como las gallinas, así que puedes criarlos.
4. **Los alces del Norte Profundo se pueden domar**, te siguen y crían cervatillos (ver
   [Alces](#alces)).
5. **Los animales domados que te siguen pasan contigo por los portales** (ver
   [Portales](#portales)).

## Incubar huevos

1. Suelta los huevos **de uno en uno** en el suelo. El mod evita que el juego los junte solos en un
   montón (lo hace cuando hay muchos objetos tirados cerca), porque un montón no se incuba. Si
   alguno ya se juntó, cógelo y vuelve a soltarlos de uno en uno.
   Los huevos no se recogen solos al pasar ni con el imán: cógelos con la tecla de usar (E).
2. Ponlo **junto a un fuego**: hoguera, chimenea, brasero… Igual que los huevos de gallina.
3. Espera **30 minutos** (configurable). Al pasar el ratón por encima del huevo verás cuánto le
   falta, o qué le falta para empezar.
4. Sale un **buicán domado**, con tantas estrellas como el huevo.

Si el fuego se apaga, la incubación vuelve a empezar desde cero, así que asegúrate de que
tenga leña. Déjalo dentro de tu base para que el huevo no desaparezca con el tiempo, como
pasa con cualquier objeto tirado fuera de ella.

## Domar buicanes salvajes

Funciona como con los lobos: deja comida en el suelo (carne cruda de ciervo, jabalí, lobo,
lox, serpiente, buscador, liebre, gallina…), deja que el buicán coma y no dejes que te vea
mientras se doma. Tarda **10 minutos** (configurable). Verás los corazones cuando esté domado.

Aviso: el buicán vuela, y no he podido comprobar en el juego que baje bien a por la comida.
Si cuesta mucho, la forma segura de conseguir buicanes domados es incubar sus huevos.

## Buicanes domados

- **Te siguen o se quedan quietos:** pulsa la tecla de usar (E) sobre ellos, como con los lobos.
- **Defienden la base:** atacan a tus enemigos y no a ti.
- **Ponen huevos:** si están bien alimentados, ponen huevos de buicán con las mismas reglas
  que las gallinas. Esos huevos se incuban igual que los demás.

## Alces

El alce del Norte Profundo (`Moose`) funciona como el jabalí:

- **Domarlo:** deja comida en el suelo cerca de él (cebada, zanahorias, nabos, cebollas, bayas,
  setas, helechos…), deja que coma y no dejes que te vea mientras se doma. Tarda **30 minutos**
  (configurable). Verás los corazones cuando esté domado.
- **Te sigue o se queda quieto:** pulsa la tecla de usar (E) sobre él.
- **Cría:** dos alces domados, bien alimentados y juntos tienen un **cervatillo**, que nace
  domado. A los **50 minutos** (configurable) se convierte en un alce adulto domado.

**En Valheim 1.0.32 el juego ya trae casi todo:** el log de la primera partida con el mod dice que
el alce ya era domable, ya criaba y los cervatillos ya crecían, y que come lo que el juego le da.
Lo que añade el mod es que **te siga o se quede quieto con E** (y que pase contigo por los
portales, ver más abajo).

**Lo que ya trae el juego se respeta.** El juego trae una silla de alce, así que puede que
parte de esto ya exista sin el mod. El mod mira el alce al cargar el mundo y solo añade lo que
le falta: si el juego ya le pone comida, tiempo de doma o crías, se quedan los del juego. La
silla de montar es siempre la del juego; el mod no la toca. En `BepInEx/LogOutput.log` aparece una
línea `Moose setup:` que dice qué ha añadido el mod y qué venía ya del juego.

No he podido probarlo en el juego. Si el alce no come lo que le dejas, mira en el log la línea
`Ignored unknown moose food` y cambia la lista `Food` de la sección `[Moose]`.

## Portales

En el juego normal, los portales solo transportan jugadores y tus animales se quedan al otro
lado. Con el mod, cuando cruzas un portal, los animales domados que **te están siguiendo** (los
que mandaste seguirte con E) y están a **15 m** o menos aparecen a tu lado al llegar. Vale para
cualquier animal domado: alces, buicanes, lobos, jabalíes, lueys, cenicerdos…

- Los que están quietos («quédate») o siguen a otro jugador no vienen.
- Si el portal está bloqueado y te devuelve al sitio, ellos tampoco se mueven.
- En `BepInEx/LogOutput.log` aparece cuántos han pasado contigo.

No he podido probarlo en el juego. Si alguno no aparece al llegar, aléjate unos pasos y vuelve
(para que el juego lo cargue) y, si sigue sin aparecer, pásame el log.

## Instalación

La instalación está en el [README principal](../README.md#instalación). La primera vez que
arrancas el juego con el mod se crea el archivo de configuración
`BepInEx/config/kirack37.VoltureTaming.cfg`.

**Multijugador:** instaladlo todos los jugadores. En Valheim, de cada animal y de cada huevo
"se encarga" un solo jugador, normalmente el que está más cerca. Si ese jugador no tiene el
mod, el huevo no se incuba y el buicán no se doma ni pone huevos mientras tanto.

## Configuración

Todas las opciones están en `BepInEx/config/kirack37.VoltureTaming.cfg`. Los cambios se
aplican al volver a entrar en el mundo.

| Sección | Opción | Por defecto | Qué hace |
| --- | --- | --- | --- |
| `General` | `CreaturePrefab` | `Volture` | Nombre interno del buicán. Solo hay que cambiarlo si una actualización del juego lo renombra. |
| `General` | `EggPrefab` | `VoltureEgg` | Nombre interno del huevo de buicán. Igual que el anterior. |
| `Eggs` | `Hatch` | `true` | Activa la incubación de huevos. |
| `Eggs` | `HatchTime` | `1800` | Segundos que el huevo tiene que estar caliente para eclosionar (1800 = 30 min). |
| `Eggs` | `RequireHeat` | `true` | Con `false`, el huevo se incuba aunque no haya fuego cerca. |
| `Eggs` | `HatchTamed` | `true` | Con `false`, el buicán que sale es salvaje. |
| `Taming` | `Enabled` | `true` | Permite domar buicanes salvajes. |
| `Taming` | `Food` | carnes crudas | Lista de objetos que comen, por nombre interno y separados por comas. Los nombres que no existan se ignoran. |
| `Taming` | `TamingTime` | `600` | Segundos que tarda en domarse un buicán alimentado y tranquilo. |
| `Taming` | `Commandable` | `true` | Permite decirles que te sigan o se queden quietos. |
| `Breeding` | `LayEggs` | `true` | Los buicanes domados ponen huevos. Necesita `Taming` → `Enabled`. |
| `Moose` | `Enabled` | `true` | Activa todo lo del alce. |
| `Moose` | `CreaturePrefab` / `CalfPrefab` | `Moose` / `Moose_calf` | Nombres internos del alce y del cervatillo. Solo hay que cambiarlos si una actualización los renombra. |
| `Moose` | `Food` | cultivos, bayas y setas | Lo que come. Solo se usa si el juego no le da comida propia. |
| `Moose` | `TamingTime` | `1800` | Segundos para domarlo. Solo se usa si el juego no lo hace domable por sí mismo. |
| `Moose` | `Commandable` | `true` | Permite decirle que te siga o se quede quieto. |
| `Moose` | `Breeding` | `true` | Los alces domados crían cervatillos. |
| `Portals` | `TamedFollowersTeleport` | `true` | Los animales domados que te siguen pasan contigo por los portales. |
| `Portals` | `Range` | `15` | Distancia máxima, en metros, a la que tienen que estar para venir contigo (1–50). |
| `Moose` | `GrowTime` | `3000` | Segundos que tarda un cervatillo en hacerse adulto (3000 = 50 min). Solo se usa si el juego no lo hace crecer por sí mismo. |

## Si algo no funciona

El mod copia la doma del lobo y la puesta de huevos de la gallina para el buicán, y la doma y
la cría del jabalí para el alce. Si una actualización del
juego cambia algo de lo que necesita, la parte afectada se desactiva y el motivo aparece en
`BepInEx/LogOutput.log`, en un mensaje que empieza por `Could not apply` o que menciona
`Volture` o `Moose`.

## Compilar desde el código

Ver [Compilar tú mismo](../README.md#compilar-tú-mismo-opcional) en el README principal. La
DLL queda en `VoltureTaming/bin/Release/VoltureTaming.dll` y, si se encuentra BepInEx, también se
copia sola a `BepInEx/plugins/VoltureTaming/`.

## Estructura del código

- `Plugin.cs`: plugin de BepInEx, configuración y aplicación de los parches.
- `VoltureSetup.cs`: al cargar el mundo, hace domable al buicán y le enseña a poner huevos.
- `MooseSetup.cs`: al cargar el mundo, añade al alce lo que le falte para domarse, seguirte y criar.
- `PortalFollowers.cs`: lleva contigo por los portales a los animales domados que te siguen.
- `EggHatcher.cs`: incubación de los huevos que hay en el suelo y texto al pasar el ratón.
- `Incubation.cs`: reglas de la incubación (cuándo empieza, cuándo eclosiona, qué se muestra).
- `PrefabTools.cs`: utilidades para copiar la configuración de otra criatura.
