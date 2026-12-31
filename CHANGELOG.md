# Changelog

All notable changes to this project will be documented here.

## 3.0.0 (unreleased)

### Changed
- Repository split by game version: all 1.6 content moved unchanged into `1.6/`; `LoadFolders.xml` loads `1.6` or `1.7`.
- 1.7: single assembly `OverpoweredToys.dll` (`net10.0`, Harmony 3, SDK-style project) containing the floor patch and cheat bed components; namespaces `OPFloorMod` and `DivineBedMod` kept so existing Defs resolve.
- 1.7: Harmony is now a mod dependency instead of a bundled `0Harmony.dll`; `PatchAll()` replaced with `PatchAll(Assembly)`.

### Added
- 1.7: Aegis Turret (`OP_ShieldTurret`): standalone turret (own Defs and textures; no vanilla Def is patched or inherited), vanilla mini-turret accuracy copied at startup, 3 tick shot interval, selective projectile dome (hostile launchers only).
- 1.7: OP Broken Reality Floor uses its own texture (`VI/Floor/BrokenReality`): the vanilla `Weather/Overlays/FlashstormPsychic` no longer exists in 1.7.
- 1.7: Aegis Turret now uses `drawerType = MapMeshAndRealTime` (turret top and shield dome were not drawn), turret top art rotated for `TurretTop.ArtworkRotation`, 20-shot bursts with a 3 tick restart so the turret re-validates its target, translations: English, Russian, Ukrainian, Simplified Chinese.
