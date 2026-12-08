# Kerbal Nonsense

**Twenty independently configurable absurd mechanics for Kerbal Space Program 1.**

Kerbal Nonsense is a deliberately silly KSP 1 mod. It does not add parts, contracts, or a new planet. It adds small (and sometimes not-so-small) interruptions to ordinary spaceflight: the Kraken nudges a part, an engine develops opinions, a parachute panics, SAS needs a moment, and the marketing department occasionally pretends the game has crashed.

Every mechanic can be switched on or off independently, and most have adjustable timing and intensity. Nothing is enabled by default; the **Normal** preset leaves the game alone.

> This is a vibecoded mod made just for fun. It is not a realism pack, a balance mod, or a substitute for testing.

---

## Supported KSP version

- **Target:** Kerbal Space Program 1.12.x and later KSP 1 builds that keep the same API.
- **Built against:** KSP 1.13.0-rc40 (Retooled) on .NET Framework 4.7.2 / C# 7.3.
- **Runtime status:** compile-tested and API-checked, but **not runtime-tested inside KSP in this environment**. See [Testing status](#testing-status).

---

## Installation

1. Build the project or download a release.
2. Copy the `GameData/KerbalNonsense` folder into your KSP installation's `GameData` folder.
   When building from source, `make` stages the DLL into `GameData/KerbalNonsense/Plugins/`
   for you; otherwise copy `bin/Release/KerbalNonsense.dll` there yourself, or use
   `make install KSP_ROOT="/path/to/Kerbal Space Program"`.
3. Start KSP and load a save.
4. Press **F10** or click the Kerbal Nonsense app-launcher icon to open the settings window.

The installed layout should look like this:

```
Kerbal Space Program/
└── GameData/
    └── KerbalNonsense/
        ├── KerbalNonsense.version
        ├── Plugins/
        │   └── KerbalNonsense.dll
        └── PluginData/
            └── KerbalNonsense.cfg   (created on first save)
```

No other dependencies are required.

---

## Using the mod

- **F10** toggles the configuration window.
- The **app launcher button** opens the same window. It can be hidden in the settings.
- The window lists all 20 mechanics with a description and an enable toggle.
- Expand a mechanic to change its key settings.
- **Normal**, **Mild Nonsense**, and **Maximum Nonsense** apply presets immediately.
- Settings are saved when the window closes, when a scene changes, and when the game quits.

### Presets

| Preset | Behaviour |
|---|---|
| **Normal** | Disables every mechanic. Stock KSP behaviour. |
| **Mild Nonsense** | Enables a curated, gentler subset. Fake crashes are disabled. |
| **Maximum Nonsense** | Enables all 20 mechanics with aggressive timing and intensity. |

Presets are a starting point: after applying one, you can still toggle or tune individual mechanics. Doing so does not prevent you from applying another preset later.

---

## The 20 mechanics

All mechanics are **off by default**. The "Mild" column shows whether the mechanic is part of the Mild Nonsense preset.

| # | Mechanic | Mild | What it does |
|---|---|---|---|
| 1 | **Kraken's Blessing** | — | Gives a random part a small unexplained velocity change. |
| 2 | **Orbital Flatulence** | Yes | Gives the whole vessel a tiny random velocity nudge. |
| 3 | **Engine Indigestion** | Yes | Temporarily changes a running engine's thrust limit, then restores it. |
| 4 | **Stage Fright** | Yes | Every stage separation has a chance to add a startled shove. |
| 5 | **Parachute Anxiety** | Yes | A stowed parachute may deploy early while descending. |
| 6 | **Fuel Gnomes** | Yes | Randomly borrows or returns a small amount of a random resource. |
| 7 | **Reaction Wheel Tantrum** | Yes | Temporarily disables one reaction wheel. |
| 8 | **SAS Skepticism** | Yes | Temporarily turns SAS off, then restores it and its mode. |
| 9 | **RCS Gremlins** | Yes | Temporarily turns RCS off, then restores it. |
| 10 | **Docking Claustrophobia** | — | Reduces a free docking port's acquisition force for a while. |
| 11 | **Weight of Regret** | — | Adds temporary extra gravity to the vessel. |
| 12 | **Joint Anxiety** | — | Temporarily weakens one structural joint. |
| 13 | **Thermal Nonsense** | — | Adds a sudden temperature increase to a random part. |
| 14 | **Solar Panel Stage Fright** | Yes | Toggles a retractable solar panel, then restores it. |
| 15 | **Antenna Paranoia** | Yes | Temporarily drops a transmitter's antenna power to zero. |
| 16 | **Kerbal Chatter** | Yes | Crew members comment on the situation, especially under high G. |
| 17 | **EVA Wobble** | Yes | Gives an EVA kerbal a small unexplained drift. |
| 18 | **Funds Nonsense** | Yes | A mysterious benefactor or invoice changes funds slightly. |
| 19 | **Reputation Nonsense** | Yes | The public's opinion drifts up or down slightly. |
| 20 | **Marketing Department** | Yes | Shows fake advertisements; Maximum also enables a fake crash dialog. |

### Mechanic IDs

Each mechanic has a stable ID used in the configuration file:

`kraken_blessing`, `orbital_flatulence`, `engine_indigestion`, `stage_fright`, `parachute_anxiety`, `fuel_gnomes`, `reaction_wheel_tantrum`, `sas_skepticism`, `rcs_gremlins`, `docking_claustrophobia`, `weight_of_regret`, `joint_anxiety`, `thermal_nonsense`, `solar_panel_stage_fright`, `antenna_paranoia`, `kerbal_chatter`, `eva_wobble`, `funds_nonsense`, `reputation_nonsense`, `marketing_department`.

---

## Configuration file

Settings are stored in:

```
GameData/KerbalNonsense/PluginData/KerbalNonsense.cfg
```

The file is created the first time settings are saved. It contains a `global` section and a `mechanics` section. Missing keys fall back to built-in defaults, so an older or partial config will still load.

Example structure:

```cfg
KERBAL_NONSENSE
{
    version = 1
    global
    {
        notifications = True
        notificationDuration = 3.5
        notificationMinInterval = 0.7
        showAppLauncher = True
        lastPreset = Custom
    }
    mechanics
    {
        kraken_blessing
        {
            enabled = False
            minInterval = 35
            maxInterval = 80
            minImpulse = 0.1
            maxImpulse = 0.45
        }
        // ...one node per mechanic...
    }
}
```

You can edit the file while KSP is closed. Values outside each mechanic's allowed range are clamped when loaded.

---

## Building from source

### Requirements

- .NET SDK (the project uses `net472` with C# 7.3).
- A KSP 1.12+ installation for the reference assemblies.

### Build

The project reads the KSP installation path from `KSPRoot`. You can set it in `KerbalNonsense.csproj.user`:

```xml
<Project>
  <PropertyGroup>
    <KSPRoot>/path/to/Kerbal Space Program</KSPRoot>
  </PropertyGroup>
</Project>
```

or pass it on the command line:

```bash
dotnet build -c Release -p:KSPRoot="/path/to/Kerbal Space Program"
```

Then run:

```bash
dotnet build -c Release
```

The build produces:

```
bin/Release/KerbalNonsense.dll
```

If `<KSPRoot>/GameData` exists, the build also copies the DLL and `KerbalNonsense.version` into:

```
<KSPRoot>/GameData/KerbalNonsense/
```

### Makefile

A `Makefile` wraps the common tasks. Run `make help` to list everything.

```bash
make                 # build and stage a ready-to-copy GameData/KerbalNonsense
make dist            # build and create dist/KerbalNonsense-<version>.zip
make install KSP_ROOT="/path/to/Kerbal Space Program"
make clean           # remove build output, staged plugin, and dist archives
```

- `make` stages the DLL into `GameData/KerbalNonsense/Plugins/`, so the whole
  `GameData/KerbalNonsense` folder can be copied straight into KSP.
- `make dist` produces a zip with the same `GameData/KerbalNonsense` layout plus
  the README and LICENSE, ready to publish as a release.
- `make install` copies the DLL and version file into an existing KSP install.
- `KSP_REF_ROOT` optionally points the compiler at a specific KSP install, for
  example `make build KSP_REF_ROOT="/path/to/KSP"`. It is separate from
  `KSP_ROOT`, which is only the install destination.

### Project layout

```
Core/            Addon, manager, base mechanic, notifications, logging, randomness
Configuration/   Persistent config and preset enum
Mechanics/       One file per mechanic (20 total)
UI/              IMGUI configuration window
Utilities/       Shared vessel/part helpers
GameData/        Distribution files (version file)
```

---

## Testing status

What was verified:

- `dotnet build -c Release` completes with **0 warnings and 0 errors**.
- The project compiles against the installed KSP 1.13.0-rc40 (Retooled) assemblies.
- KSP/Unity API signatures used by the mechanics were checked against the installed `Assembly-CSharp.dll` via IL/reflection before use.
- The DLL is copied to the KSP `GameData/KerbalNonsense/Plugins` folder by the build target.
- A reflection smoke test loaded the built assembly against the KSP reference assemblies and confirmed the `KSPAddon` attribute (`EveryScene`, `once=false`), all 20 mechanics constructing with non-empty IDs, names, and descriptions, and the `Normal` / `Mild` / `Maximum` preset values.
- A config/preset round-trip test verified that `ConfigNode` persistence creates the settings file, all 20 mechanic nodes round-trip, `Normal` disables all 20, `Mild` enables the curated 15, `Maximum` enables all 20, and enabled flags plus the last preset persist across a reload.

What was **not** verified:

- The mod was not launched inside a running KSP session in this environment. The installed KSP is a Windows build, and no in-game/display test was performed.
- No automated in-game tests exist.
- Individual mechanic behaviour under every KSP scene, time-warp state, and vessel configuration has not been exercised.

For that reason, treat this as a compile- and smoke-tested mod rather than a fully runtime-tested release. Test in a disposable save first.

---

## Limitations and safety notes

- **Nonsense can be disruptive.** Maximum Nonsense intentionally enables structural, thermal, parachute, and attitude-control effects at aggressive settings. Use Normal or Mild if you want a calm game.
- **Temporary effects are restored** when a mechanic is disabled, when a scene changes, or when the game quits. If a part is destroyed or decoupled while an effect is active, the effect is simply dropped.
- **No permanent part-definition changes** are made. Mechanics modify live module fields and restore them.
- **Joint Anxiety, Thermal Nonsense, and Parachute Anxiety** can still contribute to unintended failures, especially at Maximum settings. Disable them individually if a mission matters.
- **Notifications** use stock `ScreenMessages` and can be hidden by other UI or missed during time warp.
- **F10** may conflict with another mod's hotkey. The app-launcher button is an alternative.
- **No localization** is included; all text is English.
- The mod does not add parts, contracts, science experiments, or celestial bodies.

---

## License

GPL-3.0. See [LICENSE](LICENSE).
