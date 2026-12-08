# Birdheim VeinMining Compat

> **Notice (Birdheim 1.1.9+):** As of **Birdheim 1.1.9**, VeinMining (`local.valheim.sharedmining`) is officially included in Birdheim's built-in `LoadingGuard.Known` whitelist.  
> * **Only using VeinMining?** You no longer need this patch on Birdheim 1.1.9+ (keeping it installed is harmless, as duplicate entries are skipped automatically).  
> * **Need to whitelist other verified mods?** This plugin remains useful as a lightweight, config-driven way to selectively add other compatible mod GUIDs to `LoadingGuard.Known` without blindly disabling Birdheim's 100 m safeguard.

---

## What
A lightweight compatibility patch originally created so **Birdheim** (by *HansenbansenTeam*) and **VeinMining** (by *BranchOfYore*) could work together without restricting your bird's flight range—now also serving as a minimal, config-driven whitelist for selectively allowing other verified mods without disabling Birdheim's safeguard globally.

---

## Why
To keep the world loaded around your bird while flying far away from your character, **Birdheim** monitors Harmony patches on core Valheim world-loading and cleanup methods (such as `ZNetScene.RemoveObjects` and `ZNetScene.CreateDestroyObjects`).

If Birdheim detects an unrecognized mod hooking into these methods, it triggers a built-in safety mechanism (`LoadingGuard`) and hard-caps your bird's maximum flight distance to **100 meters** around your body—regardless of your Bird Bond skill level or config settings—logging a warning such as:
> `[Warning: Birdheim] flights stay within 100 m of the body, in one loaded area: <mod.guid> on ZNetScene.RemoveObjects`

Prior to Birdheim 1.1.12, **VeinMining** (`BranchOfYore-VeinMining`, internal BepInEx GUID `local.valheim.sharedmining`) triggered this safeguard as a false positive. Other compatible mods can still trigger the same restriction until they are officially added to Birdheim's built-in whitelist.

---

## How
Instead of modifying any mod's assembly files or blindly turning off `LoadingGuard` globally, this plugin runs once during BepInEx startup (`Awake`) after Birdheim has loaded:

1. **Reflection Lookup:** Using Harmony's `AccessTools`, it locates Birdheim's internal `LoadingGuard` class without requiring a hard assembly reference (keeping it resilient against future Birdheim updates).
2. **Selective Whitelist Injection:** It reads the configured GUIDs from its BepInEx config file (defaulting to `"local.valheim.sharedmining"`) and appends any missing entries to Birdheim's static `LoadingGuard.Known` collection.
3. **Result:** When `LoadingGuard.Check()` evaluates active Harmony patches upon loading a world, whitelisted mods are recognized as safe while Birdheim's 100 m safeguard remains fully active for any unknown or genuinely incompatible mods.

---

## Configuration
After launching the game once, a configuration file is generated at:
`BepInEx/config/lupsy.valheim.birdheimveinminingcompat.cfg`

```ini
[Whitelist]
WhitelistedGuids = local.valheim.sharedmining
```

* **Adding more mods:** Append additional internal BepInEx GUIDs separated by commas (e.g., `local.valheim.sharedmining, author.other.mod`). You can find the exact GUID in Birdheim's `LoadingGuard` warning inside `BepInEx/LogOutput.log`.
* **Caution:** Only whitelist mods you have verified to be compatible with Birdheim's world-loading logic (or after disabling conflicting object-streaming hooks in that mod's config). Changes take effect after restarting the game.

---

## Installation & Multiplayer
* **Client-side:** Because Birdheim runs its `LoadingGuard` check and area-loading logic locally on each player's client, this patch only needs to be installed on the **client** (for every player using Birdheim alongside any whitelisted mod).
* **Dedicated Servers:** Installing it on a server is not required, though keeping it in a shared server modpack will not cause any issues.
* *(Note: Multiplayer behavior has not been extensively tested yet, as this patch was developed and verified in singleplayer, but since it only modifies a local client-side whitelist, it should work identically in multiplayer sessions.)*

---

## Notes & Disclaimer
* **Minimal Footprint & Safety:** This mod does not patch any game methods directly, alter save data, or change how Birdheim operates. All it does is use Harmony's reflection utilities once on startup to append the configured GUID strings to Birdheim's existing `LoadingGuard.Known` list in memory. Still, as with any Valheim mod, **always back up your worlds and characters** and use at your own risk.
* **Birdheim 1.1.12+ Native Support:** Because Birdheim 1.1.12 officially added `local.valheim.sharedmining` to `LoadingGuard.Known`, the default VeinMining entry is automatically skipped on newer Birdheim builds and does not cause duplicates or errors.

---

## Credits
* **[Birdheim](https://thunderstore.io/c/valheim/p/HansenbansenTeam/Birdheim/)** by **HansenbansenTeam** — for the original bird companion & flight mod (and for adding native VeinMining support in 1.1.12).
* **[VeinMining](https://thunderstore.io/c/valheim/p/BranchOfYore/VeinMining/)** by **BranchOfYore** — for the original multiplayer vein-mining mod.

---

## Contact & Bug Reports
* **GitHub Issues:** [Report a bug or suggest a change](https://github.com/Lupsy00/BirdheimVeinMiningCompat/issues)