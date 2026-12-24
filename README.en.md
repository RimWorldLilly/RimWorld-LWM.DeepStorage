# LWM's Deep Storage

**A multi-stack storage mod for RimWorld 1.7.** Compatible storage buildings can keep multiple item stacks in each cell, with optional per-building storage rules.

## Requirements

- RimWorld 1.7
- Harmony 3.0 (Steam Workshop ID: 2009463077)
- Mod Package ID: LWM.DeepStorage

HugsLib is not a runtime requirement. It is used only when compiling the source in Debug configuration.

## Features

- Adds multi-stack storage buildings such as shelves, medicine cabinets, meal trays, baskets, clothing racks, weapon storage, and pallets.
- Offers an option to treat compatible vanilla and modded storage buildings as Deep Storage.
- Optional per-unit settings can adjust the label, maximum stack count, total stored mass, per-item mass, content display, overlay mode, default priority, and allowed-item filter.
- Global settings cover storing delay, delay scale, stack-size scaling, mass limits, the minimum intelligence required for animal or robot use, content display, and related UI behavior.
- Per-unit settings are stored in the mod settings data. If an item Def in a saved filter is no longer present in the active mod list, only that missing reference is skipped; valid filter entries are retained.

## Installation

1. Install the mod from Steam Workshop or download this repository.
2. Place the mod folder in RimWorld's Mods directory.
3. Enable Harmony and load Deep Storage after it.

## Build

Run Build.bat from the mod root on Windows.

- .NET SDK 10 or newer is required.
- The project references Assembly-CSharp.dll and UnityStubs.dll from the RimWorld 1.7 game root.
- Harmony 3.0 is read from Workshop path 2009463077/1.7/Assemblies/0Harmony.dll.
- The output is Assemblies/LWM.DeepStorage.dll.
- Paths are resolved relative to the project; no machine-specific drive letter is embedded.

GitHub Actions builds the same project and commits the compiled assembly after a successful build.

## Translations

The included in-game translations are English, Traditional Chinese, French, German, and Russian.

Project documentation is available in Korean and English.

## Credits and license

- Original mod and core code: Little White Mouse
- Some storage graphics used with permission from Skullywag
- Weapons cabinet and locker graphics: sumghai
- Harmony: Pardeike and the Harmony project
- See LICENSE and the per-asset license files for copyright and licensing details.

## Known limitations

This repository migration changes the source layout and build target to RimWorld 1.7 and repairs the settings-load path. Runtime verification in an actual game installation remains a separate test.
