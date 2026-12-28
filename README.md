# SVE Russian Translation Installer

SMAPI installer for the Russian localization of **Stardew Valley Expanded 1.15.11** and **Grandpa's Farm 1.15.11**.

## Exact scope

The installer validates all three installed components and updates only these localization files. The two SVE resources are the maintained Russian translations bundled in `SVE_RU_1.15.11_assets.zip`; Grandpa's Farm receives a complete 91-key Russian translation:

- `Mods/[CP] Stardew Valley Expanded/i18n/ru.json`
- `Mods/Stardew Valley Expanded Code/i18n/ru.json`
- `Mods/[CP] Grandpa's Farm/i18n/ru.json` (created if the folder or file is absent)

Required manifest IDs and versions:

- `FlashShifter.StardewValleyExpandedCP` — `1.15.11`
- `FlashShifter.SVECode` — `1.15.11`
- `FlashShifter.GrandpasFarm` — `1.15.11`

All component manifests and the SVE target files are checked before any replacement begins. The SVE `ru.json` files must already exist. Grandpa's Farm is validated by its exact manifest ID and version; its `i18n` directory and `ru.json` are created when absent. If a component, manifest, required SVE file, or expected version is missing or differs, installation stops before changing localization files.

The installer does not access or modify save files, farm data, game content, SVE assemblies, or other localization files. It creates only the missing Grandpa's Farm `i18n` directory and `ru.json` when needed. Temporary staging files are removed after use.

After SMAPI reports success, restart the game and load your existing farm. The localization is loaded by Content Patcher; the save itself does not need conversion.

## Full Grandpa's Farm localization

The embedded `grandpasfarm.ru.json` translates all **91** user-facing localization keys from the 1.15.11 `i18n/default.json`, including configuration names and descriptions, farm text, quests, events, dialogue, and both Lewis and Morris land-expansion orders. The installer validates the full 91-key resource before writing it. It preserves game tokens and dialogue control codes such as `@`, `%farm`, `$b`, `$0`, and `#$e`.

## Build

GitHub Actions uses the official `Pathoschild/SMAPI-ModBuildWorkflow` to build against .NET 6 reference assemblies and produce an installable ZIP. The final ZIP is intentionally limited to `manifest.json` and `SVERussianInstaller.dll`; translation JSON resources are embedded in the DLL.

The companion `SVE_RU_1.15.11_assets.zip` contains the two SVE resource files at their exact project paths. Grandpa's Farm resource is maintained at `Installer/Resources/grandpasfarm.ru.json`.
