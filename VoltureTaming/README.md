# VoltureTaming: cría y doma de buicanes (mod para Valheim)

En el juego normal, los buicanes (los buitres de las Tierras de Ceniza) no se pueden domar y
sus huevos solo sirven para cocinar. Con este mod:

1. **Los huevos de buicán eclosionan.** Deja un huevo en el suelo junto a un fuego y, pasado un
   rato, sale un buicán ya domado.
2. **Los buicanes salvajes se pueden domar** dándoles de comer, como a los lobos.
3. **Los buicanes domados ponen huevos**, como las gallinas, así que puedes criarlos.

## Incubar huevos

1. Suelta **un solo huevo** en el suelo (si sueltas varios juntos, se quedan en un montón y no
   se incuban).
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

## Instalación

1. Instala **BepInExPack Valheim** (desde Thunderstore o r2modman).
2. Copia `VoltureTaming.dll` en `Valheim/BepInEx/plugins/VoltureTaming/`.
3. Arranca el juego. La primera vez se crea el archivo de configuración
   `Valheim/BepInEx/config/kirack37.VoltureTaming.cfg`.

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

## Si algo no funciona

El mod copia la doma del lobo y la puesta de huevos de la gallina. Si una actualización del
juego cambia algo de lo que necesita, la parte afectada se desactiva y el motivo aparece en
`BepInEx/LogOutput.log`, en un mensaje que empieza por `Could not apply` o que menciona
`Volture`.

## Compilar desde el código

Requisitos: [.NET SDK](https://dotnet.microsoft.com/download) 8 o superior, y Valheim con
BepInEx instalado.

1. Si Valheim no está en `C:\Program Files (x86)\Steam\steamapps\common\Valheim`, copia
   `Environment.props.example` (en la raíz del repositorio) como `Environment.props` y pon tu
   ruta en `ValheimDir`.
2. Compila desde la raíz del repositorio:

   ```
   dotnet build -c Release
   ```

3. La DLL queda en `VoltureTaming/bin/Release/VoltureTaming.dll`. Si BepInEx está instalado en
   la carpeta del juego, la compilación también la copia automáticamente a
   `BepInEx/plugins/VoltureTaming/`.

## Estructura del código

- `Plugin.cs`: plugin de BepInEx, configuración y aplicación de los parches.
- `VoltureSetup.cs`: al cargar el mundo, hace domable al buicán y le enseña a poner huevos.
- `EggHatcher.cs`: incubación de los huevos que hay en el suelo y texto al pasar el ratón.
- `Incubation.cs`: reglas de la incubación (cuándo empieza, cuándo eclosiona, qué se muestra).
- `PrefabTools.cs`: utilidades para copiar la configuración de otra criatura.
