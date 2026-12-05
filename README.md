# Mods de Valheim

| Mod | Qué hace |
| --- | --- |
| [QuickDeposit](QuickDeposit/README.md) | Guardar en los cofres con una tecla, comida cocinada que se guarda sola, fabricar con los materiales de los cofres, y cosecha con imán. |
| [VoltureTaming](VoltureTaming/README.md) | Incubar huevos de buicán, domar buicanes y que los domados pongan huevos. |

Cada mod explica en su README qué hace y cómo configurarlo.

## Instalación paso a paso

Los mods se distribuyen como código: hay que compilarlos una vez en tu PC, contra tu copia del
juego. Los pasos 1 a 4 solo se hacen la primera vez.

### 1. Localiza la carpeta de Valheim

En Steam: clic derecho en **Valheim** → **Administrar** → **Ver archivos locales**. Se abre la
carpeta donde está `valheim.exe`. Apunta la ruta (por ejemplo
`C:\Program Files (x86)\Steam\steamapps\common\Valheim`).

### 2. Instala BepInEx

BepInEx es el cargador de mods que usa casi todo el mundo en Valheim. Elige **una** de estas dos
formas:

- **A mano (recomendado para estos mods):** descarga **BepInExPack Valheim** de Thunderstore
  (busca "BepInExPack Valheim" en thunderstore.io), abre el zip y copia el **contenido** de la
  carpeta `BepInExPack_Valheim` dentro de la carpeta del juego, junto a `valheim.exe`. Debe
  quedar una carpeta `BepInEx` al lado de `valheim.exe`.
- **Con r2modman:** instala "BepInExPack Valheim" en tu perfil. En el paso 6 tendrás que indicar
  la carpeta `BepInEx` de ese perfil (en r2modman: **Settings** → **Browse profile folder**).

### 3. Arranca el juego una vez

Entra hasta el menú principal y cierra el juego. Así BepInEx crea sus carpetas (`BepInEx/plugins`,
`BepInEx/config`…). Si usas r2modman, arráncalo con el botón **Start modded**.

### 4. Instala el .NET SDK

Descarga e instala el **.NET SDK 8** (o superior) desde
[dotnet.microsoft.com/download](https://dotnet.microsoft.com/download). Tiene que ser el **SDK**,
no el "Runtime".

### 5. Descarga el código

Descarga este repositorio como zip (en GitHub: botón **Code** → **Download ZIP**) y descomprímelo
donde quieras, por ejemplo en `Documentos\Valheim-mod`.

### 6. Dile dónde está tu juego (solo si hace falta)

Sáltate este paso si Valheim está en `C:\Program Files (x86)\Steam\steamapps\common\Valheim` y
BepInEx está instalado a mano en esa carpeta.

Si no, en la carpeta que has descomprimido:

1. Copia `Environment.props.example` y llama a la copia `Environment.props`.
2. Ábrela con el Bloc de notas.
3. En `ValheimDir`, pon la carpeta del paso 1.
4. Si usas r2modman, en `BepInExDir` pon la carpeta `BepInEx` de tu perfil.
5. Guarda.

### 7. Compila

1. Abre la carpeta que has descomprimido en el Explorador de archivos (la que tiene este
   `README.md` y `ValheimMods.sln`).
2. Escribe `cmd` en la barra de direcciones y pulsa Enter. Se abre una consola en esa carpeta.
3. Escribe:

   ```
   dotnet build -c Release
   ```

Al terminar debe poner `0 Error(s)` y estas dos líneas:

```
QuickDeposit instalado en ...\BepInEx\plugins\QuickDeposit
VoltureTaming instalado en ...\BepInEx\plugins\VoltureTaming
```

La compilación copia los mods sola a la carpeta de plugins de BepInEx. Si solo quieres uno de los
dos, borra la carpeta del otro dentro de `BepInEx\plugins`.

### 8. Juega

Arranca el juego (con r2modman, con **Start modded**). Para comprobar que se han cargado, abre
`BepInEx\LogOutput.log` y busca `QuickDeposit` y `VoltureTaming`. La configuración de cada mod
aparece en `BepInEx\config` después de arrancar el juego una vez con ellos.

### Multijugador

- **QuickDeposit:** basta con que lo tenga quien lo usa. Lo de la comida cocinada solo funciona
  si lo tiene el jugador que "se encarga" de esa estación de cocina (normalmente el que está más
  cerca).
- **VoltureTaming:** instaladlo todos los jugadores.

### Si algo falla

- `No encuentro Valheim en ...`: revisa `ValheimDir` en `Environment.props` (paso 6).
- `No encuentro BepInEx en ...`: haz los pasos 2 y 3, o revisa `BepInExDir` si usas r2modman.
- `dotnet` no se reconoce como comando: instala el SDK (paso 4) y abre una consola nueva.
- Cualquier otro error: copia el texto completo del error para poder corregirlo.

### Actualizar a una versión nueva

Descarga el zip nuevo, copia en él tu `Environment.props` si lo creaste, y repite el paso 7.
