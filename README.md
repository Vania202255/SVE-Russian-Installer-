# SVE Russian Translation Installer

SMAPI installer for the Russian localization of **Stardew Valley Expanded 1.15.11** and **Grandpa's Farm 1.15.11**.

## Exact scope

The installer validates all three installed components and replaces only these existing files:

- `Mods/[CP] Stardew Valley Expanded/i18n/ru.json`
- `Mods/Stardew Valley Expanded Code/i18n/ru.json`
- `Mods/[CP] Grandpa's Farm/i18n/ru.json`

Required manifest IDs and versions:

- `FlashShifter.StardewValleyExpandedCP` — `1.15.11`
- `FlashShifter.SVECode` — `1.15.11`
- `FlashShifter.GrandpasFarm` — `1.15.11`

All component manifests and all three existing target files are checked before any replacement begins. If a component, manifest, existing `ru.json`, or expected version is missing or differs, installation stops.

The installer does not access or modify save files, farm data, game content, SVE assemblies, or other localization files. It creates no persistent extra folders. Temporary staging files are removed after use.

After SMAPI reports success, restart the game and load your existing farm. The localization is loaded by Content Patcher; the save itself does not need conversion.

## Grandpa's Farm quest localization

Includes Russian translations for the three Lewis farmland-expansion quest strings:

- `Expansion.Order.01`
- `Expansion.Order.02`
- `Expansion.Order.03`

## Build

GitHub Actions uses the official `Pathoschild/SMAPI-ModBuildWorkflow` to build against .NET 6 reference assemblies and produce an installable ZIP. The final ZIP is intentionally limited to `manifest.json` and `SVERussianInstaller.dll`; translation JSON resources are embedded in the DLL.

The companion `SVE_RU_1.15.11_assets.zip` contains the two SVE resource files at their exact project paths. Grandpa's Farm resource is maintained at `Installer/Resources/grandpasfarm.ru.json`.
