# Mods de Valheim

| Mod | Qué hace |
| --- | --- |
| [QuickDeposit](QuickDeposit/README.md) | Guardar en los cofres con una tecla, comida cocinada que se guarda sola, fabricar y construir con los materiales de los cofres, cosecha con imán, ordenar y buscador de cofres. |
| [VoltureTaming](VoltureTaming/README.md) | Incubar huevos de buicán, domar buicanes y que los domados pongan huevos. Domar alces, que te sigan y que críen. Los animales domados que te siguen pasan contigo por los portales. |

Cada mod explica en su README qué hace y cómo configurarlo.

## Instalación

No hace falta compilar nada: los mods ya compilados están en
[`release/ValheimMods-plugins.zip`](release/ValheimMods-plugins.zip).

1. **Instala BepInEx** (solo la primera vez): descarga **BepInExPack Valheim** de Thunderstore
   (busca "BepInExPack Valheim" en thunderstore.io), abre el zip y copia el **contenido** de su
   carpeta `BepInExPack_Valheim` dentro de la carpeta del juego, junto a `valheim.exe`. Arranca el
   juego una vez y ciérralo, para que se creen las carpetas de BepInEx.

   La carpeta del juego se abre desde Steam: clic derecho en **Valheim** → **Administrar** →
   **Ver archivos locales**. Normalmente es
   `C:\Program Files (x86)\Steam\steamapps\common\Valheim`.

2. **Descarga** `release/ValheimMods-plugins.zip` (en GitHub: abre el archivo y pulsa el botón de
   descarga).

3. **Descomprímelo dentro de** `Valheim\BepInEx\plugins`. Debe quedar así:

   ```
   Valheim\BepInEx\plugins\QuickDeposit\QuickDeposit.dll
   Valheim\BepInEx\plugins\VoltureTaming\VoltureTaming.dll
   ```

   Si solo quieres uno de los dos mods, copia solo su carpeta.

4. **Juega.** La configuración de cada mod aparece en `Valheim\BepInEx\config` después de
   arrancar el juego una vez con ellos.

Si usas r2modman, en vez de la carpeta del juego usa la del perfil: en r2modman,
**Settings** → **Browse profile folder** → `BepInEx\plugins`, y arranca con **Start modded**.

### Multijugador

Para jugar juntos, cada jugador hace los mismos pasos en su PC (BepInEx y el zip).

- **VoltureTaming:** tenéis que tenerlo todos.
- **QuickDeposit:** basta con que lo tenga quien lo usa. Lo de la comida cocinada solo funciona
  si lo tiene el jugador que "se encarga" de esa estación de cocina (normalmente el que está más
  cerca), así que lo mejor es que lo tengáis los dos.

### Si algo no funciona

Abre `Valheim\BepInEx\LogOutput.log` y busca `QuickDeposit` o `VoltureTaming`. Si una
actualización del juego rompe alguna función, aparece una línea que empieza por
`Could not apply`; las demás funciones siguen funcionando.

Los mods están compilados para **Valheim 1.0.32** con BepInEx 5. Si Valheim se actualiza y algo
deja de funcionar, hay que recompilarlos.

## Compilar tú mismo (opcional)

Solo hace falta para cambiar el código o recompilar tras una actualización del juego.

1. Instala BepInEx en el juego (paso 1 de arriba) y el **.NET SDK 8** o superior desde
   [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download).
2. Descarga el repositorio (en GitHub: **Code** → **Download ZIP**) y descomprímelo.
3. Si Valheim no está en `C:\Program Files (x86)\Steam\steamapps\common\Valheim`, o si usas
   r2modman, copia `Environment.props.example` como `Environment.props` y pon tus rutas en
   `ValheimDir` y `BepInExDir`.
4. Abre una consola en esa carpeta (escribe `cmd` en la barra de direcciones del Explorador) y
   ejecuta:

   ```
   dotnet build -c Release
   ```

Debe terminar con `0 Error(s)`. Los mods se copian solos a `BepInEx\plugins`.

Si sale `No encuentro Valheim en ...` o `No encuentro BepInEx en ...`, revisa las rutas del
paso 3.
