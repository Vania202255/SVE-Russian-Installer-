# SVE Russian Translation Installer

SMAPI installer for the Russian localization of **Stardew Valley Expanded 1.15.11**.

## Exact scope

The installer validates both installed SVE components and replaces only these existing files:

- `Mods/[CP] Stardew Valley Expanded/i18n/ru.json`
- `Mods/Stardew Valley Expanded Code/i18n/ru.json`

Required manifest IDs and versions:

- `FlashShifter.StardewValleyExpandedCP` — `1.15.11`
- `FlashShifter.SVECode` — `1.15.11`

It does not access or modify save files, farm data, game content, SVE assemblies, or any other localization. It creates no backups or persistent extra folders. Temporary staging files are removed after use. Both component manifests and both existing target files are checked before either replacement begins.

If a component, manifest, or existing `ru.json` is missing, or the installed SVE version/ID differs, installation stops.

After SMAPI reports success, restart the game and load your existing farm. The localization is loaded by SVE; the save itself does not need conversion.

## Build

GitHub Actions uses the official `Pathoschild/SMAPI-ModBuildWorkflow` to build against .NET 6 reference assemblies and produce an installable ZIP. The final ZIP is intentionally limited to `manifest.json` and `SVERussianInstaller.dll`; translation JSON resources are embedded in the DLL.

The companion `SVE_RU_1.15.11_assets.zip` contains both resource files at their exact project paths. Upload that ZIP to the repository root on the `work/smapi-installer` branch; the workflow unpacks it before building.
