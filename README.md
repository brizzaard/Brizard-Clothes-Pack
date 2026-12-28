![Brizard Clothes Pack](docs/banner.svg)

# Brizard Clothes Pack

**Seven mods · Ten wearable items · One Windows installer**

[**Download the installer**](https://github.com/brizzaard/Brizard-Clothes-Pack/releases/latest/download/Brizard-Clothes-Pack.exe) · [Release notes and checksums](https://github.com/brizzaard/Brizard-Clothes-Pack/releases/latest) · [Installation](#installation) · [Find the clothes](#find-the-clothes) · [Preview all ten items](#preview)

Lucia’s wardrobe includes a Chicago Bulls varsity jacket, a pink APESHIT x La Secte jersey and a black 667 x Corteiz tracksuit. Jason’s collection includes Vice City and Real Madrid kits, Sean Wotherspoon sneakers and a Toronto Raptors warm-up jacket. The pack replaces existing store variants. Their original names, prices and thumbnails stay in the game.


## Installation

| Requirement | Tested configuration |
| --- | --- |
| Platform | Windows x64, .NET Framework 4.8 |
| GTA VI | Build 1.0.2.1 |
| Mod tools | [ViceRPF](https://vicehook.com/wiki/) 0.9.9 and Vodka Launcher with vicerpf_mods.dll |

1. Close the game. Download **Brizard-Clothes-Pack.exe** from the release link above. The executable is unsigned. Compare its SHA-256 with the release checksum before running it.
2. Open the installer and choose **1** to install or update. Choose **2** to check the game files without installing.
3. Press **Enter** to accept each displayed path or paste your own. Select the ViceRPF executable, the game directory containing `game_scarlett_master.exe` and your Vodka `mods` directory.
4. Wait for **Success: install**. Start the game through Vodka Launcher.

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
| Aline's Thrift Store | Shodi T-shirt, white | Pink APESHIT x La Secte 667 jersey, straight hem and crew neck |
| Aline's Thrift Store | Orson Keele track jacket, navy, red and white | Black 667 x Corteiz jacket with black inner collar and zipper facing |
| Aline's Thrift Store | Broker joggers, light heather gray | Black 667 x Corteiz joggers |

Store labels are translated from the French catalog and may vary by language. Wear the Raptors jacket closed to align the front design.

## Preview

These offline renders show all ten items. Trim, lighting and fit may vary in game.

### Jason · Men

| Vice City WADE 3 | Real Madrid MBAPPÉ 10 |
| :---: | :---: |
| ![Black and pink Vice City jersey from the front and back with matching joggers](docs/wade.png) | ![White Real Madrid jersey from the front and back with teal track pants](docs/madrid.png) |

| Toronto Raptors 1995–96 | Sean Wotherspoon |
| :---: | :---: |
| ![Front and back of the warm-up jacket](docs/raptors.png) | ![Sneaker side profile](docs/wotherspoon.png) |

### Lucia · Women

| Chicago Bulls · Varsity jacket |
| :---: |
| ![Open black jacket with ivory sleeves, five sleeve patches and the Chicago Bulls back crest](docs/bulls.png) |

| APESHIT x La Secte 667 | 667 x Corteiz |
| :---: | :---: |
| ![Pink football jersey with a straight hem, front and back](docs/apeshit.png) | ![Black track jacket and matching joggers with gold badges](docs/lucia.png) |

## Removal and troubleshooting

- **Remove** — Close the game, run the same installer and choose **3**. Use the same folders. ViceRPF removes only `brizard-clothes-pack`.
- **Shared files detected** — The listed packages overlap with the pack. Updating the pack itself is supported.
- **Game data differs** — Confirm the game folder and build. The installer refuses unknown file hashes.
- **Missing loader** — Check that `vicerpf_mods.dll` is installed in the selected Vodka mods directory. The installer does not download tools or change graphics settings.

## Build and verification

Run `./build.ps1` from Windows PowerShell to compile the installer using the included textures and patch data. The installer reads game files locally, checks their hashes and builds a temporary ViceRPF package. It does not redistribute game archives.

```powershell
.\dist\Brizard-Clothes-Pack.exe check "C:\Tools\vicerpf.exe" "C:\Games\Grand Theft Auto VI\game" "C:\Mods\Vodka"
```

Replace `check` with `install` or `uninstall` for unattended operation. Use an isolated mods directory with the loader for testing. Run `python tools/verify.py <vice-exe> <game-folder> <test-mods>` after installing there to compare all rebuilt entries. Verification requires Pillow.

For new designs, update `collection.json` and run `python tools/collect.py <vice-exe> <game-folder>` with NumPy installed and standalone builds in sibling folders. The collector rejects conflicting byte edits and duplicate textures. Recompile, test and update the release.

## Credits

Brizard · Fan-made clothing collection. All team and brand marks belong to their respective owners. [Raptors alternate logo reference](https://content.sportslogos.net/logos/6/227/full/toronto_raptors_logo_alternate_19962664.png).
