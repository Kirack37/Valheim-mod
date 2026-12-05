# Valheim-mod

<!-- nexo:contexto -->
Tipo: personal
Equipo: dev, revisor-seguridad, planificador, depurador, revisor, tester, verificador, investigador, documentador

## Qué es
Mods de Valheim (BepInEx + Harmony, C# net462): QuickDeposit (cofres, comida, fabricar desde cofres, cosecha con imán, ordenar, buscador) y VoltureTaming (incubar huevos y domar buicanes).

## Stack
- C# net462
- BepInEx 5
- HarmonyX
- Unity (Valheim 1.0.32)

## Comandos
- `~/.dotnet/dotnet build -c Release` desde WSL: Environment.props apunta a `/mnt/c/Program Files (x86)/Steam/steamapps/common/Valheim` y la DLL se copia sola a `BepInEx/plugins/<Mod>/` del juego
- API real del juego: descompilar `valheim_Data/Managed/assembly_valheim.dll` con `ilspycmd` (en `~/.dotnet/tools`, `DOTNET_ROLL_FORWARD=Major`) al scratchpad; nunca al repo

## Reglas
- Commit y push a origin/main permitidos, autor María Correa <mariacorgr@gmail.com>; nunca --force
- Textos de cara al jugador y README en español
- Al cambiar un mod: subir su versión en Plugin.cs, actualizar su README y regenerar el zip de release
- No se puede probar en el juego desde aquí: decir siempre qué se verificó y qué no
- No tocar: Environment.props (local, no versionado)

## Ficha
- Ficha completa: `docs/nexo-ficha.md` (léela solo cuando haga falta: arquitectura, entornos, despliegue, decisiones).
<!-- /nexo:contexto -->
