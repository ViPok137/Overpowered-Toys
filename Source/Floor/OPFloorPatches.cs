using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OPFloorMod
{
    // Namespace kept from the 1.6 assembly. The old OPFloorHarmony bootstrap class is gone:
    // patching now happens once in OverpoweredToys.OPToysBootstrap.
    //
    // Patching GetStatValue is a hot path: keep the checks as cheap as possible.
    [HarmonyPatch(typeof(StatExtension), nameof(StatExtension.GetStatValue), new Type[] { typeof(Thing), typeof(StatDef), typeof(bool), typeof(int) })]
    public static class Patch_StatExtension_GetStatValue
    {
        // Cache the Def so it is not looked up by string on every call.
        private static TerrainDef cachedTerrainDef;
        private static TerrainDef TargetTerrain
        {
            get
            {
                if (cachedTerrainDef == null)
                    cachedTerrainDef = DefDatabase<TerrainDef>.GetNamedSilentFail("OP_BrokenRealityFloor");
                return cachedTerrainDef;
            }
        }

        // Parameter names (thing, stat) match the original method: Harmony binds by name.
        public static void Postfix(Thing thing, StatDef stat, ref float __result)
        {
            // 1. cheapest check first
            if (stat != StatDefOf.MoveSpeed) return;

            // 2. must be a spawned pawn
            if (!(thing is Pawn pawn) || !pawn.Spawned) return;

            // 3. terrain check
            if (pawn.Map.terrainGrid.TerrainAt(pawn.Position) == TargetTerrain)
            {
                __result *= 10f;
            }
        }
    }
}
