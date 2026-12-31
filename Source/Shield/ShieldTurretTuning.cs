using System.Reflection;
using RimWorld;
using Verse;

namespace OverpoweredToys
{
    /// <summary>
    /// Startup glue for the aegis turret. The turret, its gun and its projectile are standalone Defs
    /// (nothing vanilla is patched or inherited); this class only:
    ///  1. copies the vanilla mini-turret gun's accuracy stats, range, forced miss radius and shot
    ///     sounds into our gun (read-only access to the vanilla def), so "vanilla accuracy" stays true
    ///     even when the base game changes those numbers;
    ///  2. makes the placement preview ring follow the real dome radius.
    ///
    /// The 3 tick cadence is declared in XML (verb: ticksBetweenBurstShots = 3, no warmup; building: no burst
    /// warmup/cooldown) and kept constant across bursts by Building_OPShieldTurret. Verified in Verb.VerbTick /
    /// TryCastNextBurstShot of 1.6 and 1.7: inside a burst, shots are exactly ticksBetweenBurstShots ticks apart
    /// while Building_TurretGun.Tick runs every tick (its logic lives in Tick, not TickInterval).
    /// </summary>
    internal static class ShieldTurretTuning
    {
        public const string TurretDefName = "OP_ShieldTurret";
        public const string GunDefName = "OP_Gun_ShieldTurret";
        private const string VanillaGunDefName = "Gun_MiniTurret";

        // VerbProperties.forcedMissRadius is private (only the ForcedMissRadius getter is public), so it is copied by reflection.
        private static readonly FieldInfo ForcedMissRadiusField =
            typeof(VerbProperties).GetField("forcedMissRadius", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        public static void Apply()
        {
            ThingDef gun = DefDatabase<ThingDef>.GetNamedSilentFail(GunDefName);
            if (gun != null)
            {
                InheritVanillaGunTraits(gun);
            }

            // One source of truth for the dome radius: the vanilla placement preview
            // (Designator_Place draws specialDisplayRadius) follows the comp radius.
            ThingDef turret = DefDatabase<ThingDef>.GetNamedSilentFail(TurretDefName);
            if (turret != null)
            {
                CompProperties_SelectiveShield shield = turret.GetCompProperties<CompProperties_SelectiveShield>();
                if (shield != null)
                {
                    turret.specialDisplayRadius = shield.radius;
                }
            }
        }

        private static void InheritVanillaGunTraits(ThingDef gun)
        {
            ThingDef vanilla = DefDatabase<ThingDef>.GetNamedSilentFail(VanillaGunDefName);
            if (vanilla == null)
            {
                Log.Warning("[Overpowered Toys] Vanilla gun '" + VanillaGunDefName + "' not found; the aegis turret keeps the accuracy values declared in its Def.");
                return;
            }

            CopyStat(vanilla, gun, StatDefOf.AccuracyTouch);
            CopyStat(vanilla, gun, StatDefOf.AccuracyShort);
            CopyStat(vanilla, gun, StatDefOf.AccuracyMedium);
            CopyStat(vanilla, gun, StatDefOf.AccuracyLong);

            VerbProperties from = FirstVerb(vanilla);
            VerbProperties to = FirstVerb(gun);
            if (from == null || to == null)
            {
                return;
            }

            to.range = from.range;
            if (ForcedMissRadiusField != null)
            {
                ForcedMissRadiusField.SetValue(to, ForcedMissRadiusField.GetValue(from));
            }
            to.soundCast = from.soundCast;
            to.soundCastTail = from.soundCastTail;
            to.muzzleFlashScale = from.muzzleFlashScale;
        }

        private static void CopyStat(ThingDef from, ThingDef to, StatDef stat)
        {
            to.SetStatBaseValue(stat, from.GetStatValueAbstract(stat, null));
        }

        private static VerbProperties FirstVerb(ThingDef def)
        {
            var verbs = def.Verbs;
            return (verbs != null && verbs.Count > 0) ? verbs[0] : null;
        }
    }
}
