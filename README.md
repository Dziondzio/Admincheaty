# AdminCheats Plugin for CS2

AdminCheats is a **CounterStrikeSharp** plugin for Counter-Strike 2 that provides advanced administration tools and "cheats" for server admins. These features are designed for testing, administration, or fun servers and should be used responsibly.

## 🚀 Features

- **Wallhack (!dwh)**
  - Toggles a Radar Hack and Player Glow/Color to see enemies through walls.
  - *Note: Some visual effects may be visible to all players depending on server settings.*

- **Aimbot (!daim)**
  - Toggles an **AimLock** mechanism.
  - Automatically locks your aim onto the nearest enemy's head when you hold the attack button.

- **NoSmoke (!dnsm)**
  - Removes smoke grenades from the map instantly.
  - Useful for checking angles or clearing the server.

- **Ghost Mode (!dinv)**
  - Toggles **Invisibility**.
  - When enabled, the admin becomes completely invisible (model and weapons).
  - Shadow strength is set to 0.

- **AntiFlash (!daf)**
  - Toggles **Flash Immunity** and **Super Flash**.
  - **Immunity:** You will not be blinded by any flashbangs (Flash Duration = 0).
  - **Super Flash:** Flashbangs thrown by you will blind enemies for **6.5 seconds** (longer than standard).

## 🛠️ Commands

| Command | Alias | Description | Permission |
| :--- | :--- | :--- | :--- |
| `!dwh` | `/dwh` | Toggle Wallhack / ESP | `@css/cheats` |
| `!daim` | `/daim` | Toggle Aimbot (AimLock) | `@css/cheats` |
| `!dnsm` | `/dnsm` | Toggle NoSmoke (Remove Smokes) | `@css/cheats` |
| `!dinv` | `/dinv` | Toggle Ghost Mode (Invisibility) | `@css/cheats` |
| `!daf` | `/daf` | Toggle AntiFlash & Super Flash | `@css/cheats` |

## 📦 Installation

1. Install [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) on your CS2 server.
2. Download the `AdminCheats.dll` (or build it from source).
3. Place the `AdminCheats` folder (containing the `.dll` and any config files) into your server's `addons/counterstrikesharp/plugins/` directory.
4. Restart the server or load the plugin.

## ⚠️ Disclaimer

This plugin includes features that manipulate game mechanics (rendering, aim, visibility).
- **Use at your own risk.**
- Ensure you have permission to use these features on the server.
- The `FollowCS2ServerGuidelines` setting in `core.json` of CounterStrikeSharp might need to be set to `false` for some features (like coloring player models) to work correctly without restrictions.

## 🏗️ Build

Requirements:
- .NET 8.0 SDK

```bash
dotnet build
```
