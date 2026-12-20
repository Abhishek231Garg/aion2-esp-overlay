# Aion2 Esp Overlay

<p align="center"><img src="docs/screenshots/aion2-esp-overlay-main.png" alt="AION 2 ESP Overlay — Settings" width="100%" /></p>
<p align="center"><sub>AION 2 ESP Overlay — attach, toggle ESP boxes, health bars, skeleton, distance, name tags, visibility check, aimbot FOV/smooth/bone, bind hotkeys, save config.j</sub></p>

**aion2-esp-overlay** is a standalone Windows overlay that draws ESP boxes, health bars, and distance readouts for AION 2 by reading the game's process memory through a signed kernel driver and painting on a transparent DirectX layer. It ships as a single `.exe` with an imgui settings panel, a hotkey binder, and a JSON config file next to the binary. No installer, no launcher, no background service.

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![License](https://img.shields.io/badge/license-MIT-lightgrey)
![Status](https://img.shields.io/badge/status-active-brightgreen)

- [Download](#download)
- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Usage](#usage)
- [Configuration](#configuration)
- [Links](#links)
- [Building from source](#building-from-source)
- [Roadmap](#roadmap)
- [Disclaimer](#disclaimer)
- [License](#license)
- [Contributing](#contributing)

## Download

All builds are published on the releases page.

**../../releases/latest**

1. Open the releases page.
2. Click the latest `.exe` under Assets.
3. Extract the archive and run the `.exe` as administrator.

> [!NOTE]
> The releases page always points to the latest stable build. Third-party mirrors may bundle modified binaries and are not safe to run.

**[Download the latest build](../../releases/latest)**

## Features

- **ESP boxes** — draws a 2D bounding box around every enemy entity found by the entity-list signature scan, colored by faction.
- **Health and shield bars** — reads current HP and shield values from the entity struct and renders them on the left edge of each box.
- **Distance readout** — computes meters from local player position to each target and prints it under the box.
- **Skeleton overlay** — reads the bone matrix and draws a 19-bone skeleton; toggle per bone group in the panel.
- **Name and level tags** — pulls the UTF-16 name string and level byte from the entity record and renders above the box.
- **Aimbot** — mouse-event aim with a configurable FOV circle, smoothness value, and bone target (head, chest, pelvis).
- **Visibility check** — traces against the game's collision mesh before drawing a target; hidden targets render in a dim color.
- **Hotkey binder** — assign any VK code to toggle ESP, aimbot, or the panel; bindings are saved in `config.json`.
- **DirectX overlay** — paints on a transparent `WS_EX_LAYERED` window so the game window does not need to be borderless.
- **Process attach** — finds the AION 2 process by window title, so no PID argument is needed.

> [!WARNING]
> Use this only in your own sessions or on servers that allow it. The author takes no responsibility for bans, account loss, or disciplinary action from the game's publisher.

## Requirements

- Windows 10 or 11, 64-bit.
- Administrator rights — the driver service requires elevation to load.
- Visual C++ 2019–2022 Redistributable (x64).
- .NET Framework 4.8 for the settings panel.
- Secure Boot must be off or the test-signing key present for the driver to load on some systems.

## Installation

1. Open the releases page.
2. Download the latest archive.
3. Extract it to a folder you can write to, such as `C:\aion2-overlay`.
4. Right-click the `.exe` and choose Run as administrator.
5. Accept the UAC prompt and wait for the driver service to start.
6. Launch AION 2; the overlay attaches automatically when the game window appears.

## Usage

1. Start the game first, then run the `.exe` as administrator.
2. Press `Insert` to open the settings panel.
3. Enable ESP and pick the box, bar, and skeleton toggles you want.
4. Press `F1` to toggle ESP, `F2` for the aimbot, `F3` to hide the panel.
5. Change any binding in the Hotkeys tab; it writes back to `config.json` on close.
6. Press `End` to detach the overlay and unload the driver.

```text
[ ] ESP boxes            [ ] Skeleton
[ ] Health bars          [ ] Distance
[ ] Name tags            [ ] Visibility check
[ ] Aimbot               FOV: 120   Smooth: 8

  [ Save ]          [ Unload ]
```

## Configuration

Settings are stored in `config.json` next to the executable.

```json
{
  "esp": true,
  "aimbot": false,
  "fov": 120,
  "smooth": 8,
  "target_bone": "head",
  "hotkey_esp": "F1",
  "hotkey_panel": "Insert"
}
```

## Links

- Downloads: [../../releases/latest](../../releases/latest)
- Source code: https://github.com/Abhishek231Garg/aion2-esp-overlay
- Issue tracker: https://github.com/Abhishek231Garg/aion2-esp-overlay/issues

## Building from source

Source is published for transparency and end users should use the ready build.

```bash
git clone https://github.com/Abhishek231Garg/aion2-esp-overlay.git
cd aion2-esp-overlay
msbuild aion2-esp-overlay.sln /p:Configuration=Release /p:Platform=x64
```

## Roadmap

- [x] Entity-list signature scan for the current patch.
- [x] DirectX overlay with the imgui panel.
- [x] `config.json` persistence and hotkey binder.
- [ ] Fix the skeleton draw on the newest patch; one bone index is off by 4.
- [ ] Per-weapon aimbot FOV profiles.
- [ ] Item and chest ESP for the open-world zones.
- [ ] Not planned: kernel-mode anti-cheat bypass. If the game adds a hypervisor check, this tool will not run.

## Disclaimer

Provided as is, with no warranty of any kind. The user is responsible for how the tool is used and for any consequences that follow, including account bans. This is a hobbyist project for studying memory offsets and overlay rendering.

## License

MIT License — see the LICENSE file.

## Contributing

Open an issue before a pull request. Match the existing code style and keep changes scoped to one feature.

**[Download the latest build](../../releases/latest)**