![Brizard Clothes Pack](docs/banner.svg)

# Brizard Clothes Pack

**Eight mods · Eleven wearable items · One Windows installer**

[**Download the installer**](https://github.com/brizzaard/Brizard-Clothes-Pack/releases/latest/download/Brizard-Clothes-Pack.exe) · [Release notes and checksums](https://github.com/brizzaard/Brizard-Clothes-Pack/releases/latest) · [Installation](#installation) · [Find the clothes](#find-the-clothes) · [Preview all eleven items](#preview)

Lucia’s wardrobe includes Air Max Plus Triple Black sneakers, a Chicago Bulls varsity jacket, a pink APESHIT x La Secte jersey and a black 667 x Corteiz tracksuit. Jason’s collection includes Vice City and Real Madrid kits, Sean Wotherspoon sneakers and a Toronto Raptors warm-up jacket. The pack replaces existing store variants. Their original names, prices and thumbnails stay in the game.


## Installation

| Requirement | Tested configuration |
| --- | --- |
| Platform | Windows x64, .NET Framework 4.8 |
| GTA VI | Build 1.0.2.1 |
| Mod tools | [ViceRPF](https://vicehook.com/wiki/) 0.9.9 and a launcher with vicerpf_mods.dll |

1. Close the game. Download **Brizard-Clothes-Pack.exe** from the release link above. The executable is unsigned. Compare its SHA-256 with the release checksum before running it.
2. Open the installer and choose **1** to install or update. Choose **2** to check the game files without installing.
3. Select ViceRPF, the game folder containing `game_scarlett_master.exe` and the launcher profile. Paste the launcher folder from the table below.
4. Check the displayed destination and type **YES**. After **Success: install**, start your launcher.

| Launcher | Select this folder | Destination |
| --- | --- | --- |
| [Vodka](https://github.com/skuza-oss/vodka/releases) | Folder containing `vodka.exe` | `mods` beside the runtime |
| [Tequila 0.8.2](https://github.com/recompdev/tequila/releases/tag/v0.8.2) · experimental | Folder containing `tequila-launcher.exe` and `tequila.exe` | `mods` beside the runtime |
| [larp-more-better 0.9.1](https://github.com/larp-more-better/larp-more-better/releases/tag/v0.9.1) | Folder containing `larp-launcher.exe` and `bin` | `mods` next to `bin` |

For Tequila and larp-more-better, use the Windows x64 releases linked above and [ViceRPF Mod Loader 0.2.8](https://github.com/0x000NULL/vicerpf-modloader/releases/tag/v0.2.8). Put `vicerpf_mods.dll` in the destination before installing. The installer checks the launcher and loader SHA-256 values for these two profiles. Other builds must be verified before they can be added. Vodka retains its existing file-presence checks.

The new profiles target the console game files on Windows. Native PC mode and redirected mod folders are outside the tested setup. Tequila loads DLLs from [its runtime folder](https://github.com/recompdev/tequila/blob/v0.8.2/apps/larp/src/mods.rs), but archive redirection in game is unconfirmed. See the [loader compatibility notes](https://github.com/0x000NULL/vicerpf-modloader#readme) for larp-more-better. Tests cover package deployment and readback, not in-game rendering.

> **Already using individual mods?** The installer stops when an installed ViceRPF package edits the same files. Keep copies of your current installers. Remove conflicting packages through ViceRPF before switching, or keep your current setup. The pack will never remove them for you.

## Find the clothes

### Jason / Men

| Store | Original selection | Replacement |
| --- | --- | --- |
| Endzone | Richardson 35 jersey · blue and orange | Vice City WADE 3 |
| Endzone | Los Santos Pounders pants · black | Matching Vice City joggers |
| Eris, Sahara Arena | Vice City Manatees football jersey · neon pink | Real Madrid MBAPPÉ 10 |
| Eris, Sahara Arena | Eris Origins joggers · space gray dye and white stripe | Teal Real Madrid track pants |
| Dr Froogal | Dirty Eris Strife 90 · rainbow tiger print | Nike Air Max 1/97 Sean Wotherspoon |
| Aline’s Thrift Store | Void varsity jacket · midnight blue and white | Toronto Raptors 1995–96 warm-up jacket |

### Lucia / Women

| Store | Original selection | Replacement |
| --- | --- | --- |
| Endzone | Los Santos Pounders jacket, leather sleeves and black | Chicago Bulls varsity jacket, open front |
| Alpha Sports · Ocean Beach | Running Sneakers · cushioned mesh shoes, white and light pink ($75) | Nike Air Max Plus Triple Black |
| Aline's Thrift Store | Shodi T-shirt, white | Pink APESHIT x La Secte 667 jersey, straight hem and crew neck |
| Aline's Thrift Store | Orson Keele track jacket, navy, red and white | Black 667 x Corteiz jacket with black inner collar and zipper facing |
| Aline's Thrift Store | Broker joggers, light heather gray | Black 667 x Corteiz joggers |

Store labels are translated from the French catalog and may vary by language. Wear the Raptors jacket closed to align the front design.

## Preview

These offline renders show all eleven items. Trim, lighting and fit may vary in game.

### Jason · Men

| Vice City WADE 3 | Real Madrid MBAPPÉ 10 |
| :---: | :---: |
| ![Black and pink Vice City jersey from the front and back with matching joggers](docs/wade.png) | ![White Real Madrid jersey from the front and back with teal track pants](docs/madrid.png) |

| Toronto Raptors 1995–96 | Sean Wotherspoon |
| :---: | :---: |
| ![Front and back of the warm-up jacket](docs/raptors.png) | ![Sneaker side profile](docs/wotherspoon.png) |

### Lucia · Women

| Chicago Bulls · Varsity jacket | Nike · Air Max Plus Triple Black |
| :---: | :---: |
| ![Open black jacket with ivory sleeves, five sleeve patches and the Chicago Bulls back crest](docs/bulls.png) | ![Black mesh runners with tonal cage and smoked air windows](docs/tn.png) |

| APESHIT x La Secte 667 | 667 x Corteiz |
| :---: | :---: |
| ![Pink football jersey with a straight hem, front and back](docs/apeshit.png) | ![Black track jacket and matching joggers with gold badges](docs/lucia.png) |

## Removal and troubleshooting

- **Remove** — Close the game, run the same installer and choose **3**. Use the same folders. ViceRPF removes only `brizard-clothes-pack`.
- **Shared files detected** — The listed packages overlap with the pack. Updating the pack itself is supported.
- **Game data differs** — Confirm the game folder and build. The installer refuses unknown file hashes.
- **Missing loader** — Check that `vicerpf_mods.dll` is installed in the selected mods directory. The installer does not download tools or change graphics settings.

## Build and verification

Run `./build.ps1` from Windows PowerShell to compile the installer using the included textures and patch data. The installer reads game files locally, checks their hashes and builds a temporary ViceRPF package. It does not redistribute game archives.

```powershell
.\dist\Brizard-Clothes-Pack.exe check "C:\Tools\vicerpf.exe" "C:\Games\Grand Theft Auto VI\game" lmb "D:\LarpMoreBetter-0.9.1"
```

Use `vodka`, `tequila` or `lmb` before the launcher folder. The legacy four-argument form takes a direct Vodka mods path. Replace `check` with `install` or `uninstall` for unattended operation. Use an isolated mods directory with the loader for testing. Run `python tools/verify.py <vice-exe> <game-folder> <test-mods>` after installing there to compare all rebuilt entries. Verification requires Pillow.

For new designs, update `collection.json` and run `python tools/collect.py <vice-exe> <game-folder>` with NumPy installed and standalone builds in sibling folders. The collector rejects conflicting byte edits and duplicate textures. Recompile, test and update the release.

### Build individual installers

From the pack directory, after building the corresponding standalone ZIP in its sibling repository, run the following with the mod ID from `collection.json`.

~~~powershell
python tools/collect.py $vice $game lucia-chicago-bulls
./build.ps1 -Single lucia-chicago-bulls
~~~

Each installer embeds only its own patches, textures and package manifest. Install one standalone or use the pack for multiple outfits. Reusing the same source keeps all launcher checks consistent.

## Credits

Brizard · Fan-made clothing collection. All team and brand marks belong to their respective owners. [Raptors alternate logo reference](https://content.sportslogos.net/logos/6/227/full/toronto_raptors_logo_alternate_19962664.png).
