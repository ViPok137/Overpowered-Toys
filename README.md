# Overpowered Toys

[![Steam Workshop](https://img.shields.io/badge/Steam-Workshop-1b2838?logo=steam)](https://steamcommunity.com/sharedfiles/filedetails/?id=3578460018)

> Previously known as ~~Cheat Beds~~

**Overpowered Toys** is a cheat mod for RimWorld.

This mod adds intentionally broken furniture that completely removes sleep, medical management, and comfort control from the game.

If you need balance — this mod is not for you.  
If you want your colony to stop suffering — read on.

---

## What This Mod Does

- Removes sleep delays  
- Makes treatment trivial  
- Boosts mood and room stats to absurd levels  
- Removes micromanagement  

---

## Cheat Furniture

- **Cheat Single Bed**
- **Cheat Double Bed**
- **Cheat Animal Bed** (spot, sleeping box & animal lounger)
- **Cheat End Table**
- **Cheat Double Shelf** with extreme capacity
- **OP Broken Reality Floor** — a floor that gives ×10 movement speed
- **Aegis Turret** (1.7 only) — mini-turret with vanilla accuracy, one shot every 3 ticks, and a dome that blocks only hostile projectiles

---

## Usage

1. Build the cheat furniture  
2. Assign it  
3. Forget about balance  

Works for colonists, prisoners, and animals.

---

## Important

- The mod is intentionally broken.  
- All content is cheat-level.  
- Balance is not intended.  

---

## Repository layout

| Folder | Purpose |
|---|---|
| `About/`, `LoadFolders.xml` | shared mod metadata and per-version loading |
| `1.6/` | **frozen** RimWorld 1.6 release (Defs, Textures, Languages, prebuilt Assemblies, old Source) |
| `1.7/` | RimWorld 1.7 content: Defs, Patches, Languages, Textures; `Assemblies/` is the build output |
| `Source/` | C# project for 1.7 (`net10.0`, Harmony 3) |

### Building the 1.7 assembly

```
dotnet build Source/OverpoweredToys.csproj -c Release -p:RimWorldDir="D:\\Games\\Crack\\RimWorld"
```

References `Assembly-CSharp`, `UnityStubs` and `Waylith` from `RimWorldWin64_Data/Managed` (override with `-p:RimWorldManagedDir=...` if the 1.7 layout differs). Output goes to `1.7/Assemblies/`.

---

## Support the Author

If you like the mod and want to support development:

[![Ko-fi](https://i.imgur.com/GibXwNP.png)](https://ko-fi.com/C0C11T5JIB)

[![Buy Me a Coffee](https://i.imgur.com/4z4GAVH.png)](https://www.buymeacoffee.com/vipok)


## License
This project is licensed under the GNU GPL v3.0.
See the LICENSE file for details.
