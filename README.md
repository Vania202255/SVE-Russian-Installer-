# SVE Russian Translation Installer

SMAPI installer for the Russian localization of Stardew Valley Expanded 1.15.11. The installer replaces only the two existing `i18n/ru.json` files for Content Patcher and SVE Code. It does not access or modify save files, farm data, game content, SVE assemblies, or other localization files. It validates both component manifests and versions before staging either replacement. GitHub Actions builds an installable ZIP containing only the manifest and compiled DLL; translation JSON resources are embedded in the DLL.
