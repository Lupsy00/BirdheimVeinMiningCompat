# Changelog

## 1.1.1
* Added notice to `README.md` and `manifest.json` that VeinMining (`local.valheim.sharedmining`) is now natively whitelisted in **Birdheim 1.1.9+**.
* Clarified that the plugin remains safe to keep installed (duplicate entries are skipped automatically) and continues to work as a selective, config-driven whitelist for other verified mods.

## 1.1.0
* Added BepInEx configuration (`lupsy.valheim.birdheimveinminingcompat.cfg`) with a `WhitelistedGuids` option to allow whitelisting additional verified mod GUIDs alongside VeinMining (`local.valheim.sharedmining`).
* Preserves Birdheim's `LoadingGuard` safeguard for all non-whitelisted mods.
* Updated plugin assembly version to `1.1.0` and improved startup logging.

## 1.0.2
* Added `CHANGELOG.md` to the Thunderstore package.

## 1.0.1
* Added GitHub repository link to `manifest.json` and `README.md`.
* Added contact and bug report section.

## 1.0.0
* Initial release.
* Adds VeinMining (`local.valheim.sharedmining`) to Birdheim's `LoadingGuard.Known` whitelist.