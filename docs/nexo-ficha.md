---
nexo: ficha
tipo: personal
actualizada: 2026-12-05
---
# Ficha — Valheim-mod

> Se lee solo cuando hace falta. El contexto corto que se carga siempre está en `CLAUDE.md`. Tras una misión que cambie estructura, stack o despliegue, NEXO propone actualizar esta ficha (no la cambia sin tu OK).

## Objetivo y público
Mods para jugar con amigos; se distribuyen ya compilados en release/ValheimMods-plugins.zip.

**Para quién:** María y su grupo de juego (instalan desde el zip, sin compilar).

## Estructura y arquitectura
Un proyecto .csproj por mod en ValheimMods.sln. Directory.Build.props/.targets centralizan referencias al juego (assembly_valheim y Unity desde Valheim/valheim_Data/Managed) y BepInEx, y copian la DLL a BepInEx/plugins/<Mod>/. Environment.props (no versionado) fija la ruta del juego. Cada parche Harmony se aplica por separado para que una actualización del juego rompa solo una función.

Carpetas de primer nivel: `QuickDeposit/`, `VoltureTaming/`, `release/`

## Componentes principales
- QuickDeposit/
- VoltureTaming/
- release/ValheimMods-plugins.zip
- Directory.Build.props/.targets

## Stack y versiones
- C# net462
- BepInEx 5
- HarmonyX
- Unity (Valheim 1.0.32)


## Comandos
- dotnet build -c Release (necesita Valheim + BepInEx; ruta en Environment.props)

## Entornos y despliegue
**Entornos:** Local (Windows con Valheim; WSL para editar).

**Despliegue:** Actualizar release/ValheimMods-plugins.zip con las DLL compiladas y subirlo a main.

Remoto: github.com.

## Reglas y restricciones
- Commit y push a origin/main permitidos, autor María Correa <mariacorgr@gmail.com>; nunca --force
- Textos de cara al jugador y README en español
- Al cambiar un mod: subir su versión en Plugin.cs, actualizar su README y regenerar el zip de release
- No se puede probar en el juego desde aquí: decir siempre qué se verificó y qué no
- No tocar: Environment.props (local, no versionado)

## Decisiones
Mods distribuidos precompilados para que los jugadores no compilen

## Pendientes
Compilar y probar en WSL contra las DLL reales del juego

<!-- nexo:huella eyJzdGFjayI6W10sInNjcmlwdHMiOltdLCJjaSI6W10sImhvc3QiOiJnaXRodWIuY29tIiwiZGlycyI6WyJRdWlja0RlcG9zaXQiLCJWb2x0dXJlVGFtaW5nIiwicmVsZWFzZSJdfQ== -->
