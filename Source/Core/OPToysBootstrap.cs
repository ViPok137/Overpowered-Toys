using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace OverpoweredToys
{
    /// <summary>
    /// Single entry point of the assembly. Runs once after all Defs are loaded.
    /// Harmony 3: PatchAll() without arguments is deprecated, so the assembly is passed explicitly.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class OPToysBootstrap
    {
        public const string HarmonyId = "com.vipok.overpoweredtoys";

        static OPToysBootstrap()
        {
            try
            {
                new Harmony(HarmonyId).PatchAll(Assembly.GetExecutingAssembly());
            }
            catch (Exception e)
            {
                Log.Error("[Overpowered Toys] Harmony patching failed: " + e);
            }

            try
            {
                ShieldTurretTuning.Apply();
            }
            catch (Exception e)
            {
                Log.Error("[Overpowered Toys] Shield turret tuning failed: " + e);
            }
        }
    }
}
