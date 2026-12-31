using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OverpoweredToys
{
    /// <summary>
    /// Vanilla projectile interceptor that is only up while hostile units are near.
    ///
    /// Interception itself (faction check, outgoing shots, geometry) is entirely vanilla:
    /// CompProjectileInterceptor.CheckIntercept. This class only decides WHEN the dome is active,
    /// using the vanilla "activated" mode: Active is true while
    /// TicksGame &lt;= activatedTick + Props.activeDuration. Calling Activate() while hostiles are
    /// near keeps it up; when they leave, the dome fades after activeDuration ticks.
    ///
    /// No Harmony patches are needed. Requires in the Def:
    ///   activated = true, activeDuration >= scanIntervalTicks + desired linger,
    ///   hitPoints > 0 (a large number), chargeDurationTicks = 0.
    /// hitPoints must be positive: with the default -1 the vanilla charge state is never reset
    /// after the first time the dome expires, and the shield would stay off forever.
    /// </summary>
    public class CompSelectiveShield : CompProjectileInterceptor
    {
        // Not saved: after loading, the first tick scans immediately.
        private int nextScanTick;

        public new CompProperties_SelectiveShield Props
        {
            get { return (CompProperties_SelectiveShield)props; }
        }

        public override void CompTick()
        {
            base.CompTick();

            int now = GenTicks.TicksGame;
            if (now < nextScanTick)
            {
                return;
            }

            nextScanTick = now + ScanInterval;

            if (HasHostileInScanRange())
            {
                Activate();
            }
        }

        // The dome must still be up when the next scan runs, otherwise it would flicker.
        private int ScanInterval
        {
            get
            {
                int interval = Props.scanIntervalTicks;
                int duration = Props.activeDuration;
                if (duration > 1 && interval >= duration)
                {
                    interval = duration - 1;
                }
                return interval < 1 ? 1 : interval;
            }
        }

        private bool HasHostileInScanRange()
        {
            Faction faction = parent.Faction;
            if (faction == null)
            {
                return false; // no faction, so "hostile" is undefined
            }

            Map map = parent.Map;
            if (map == null)
            {
                return false;
            }

            // Cached set maintained by the game; no map-wide Thing scan here.
            HashSet<IAttackTarget> targets = map.attackTargetsCache.TargetsHostileToFaction(faction);
            if (targets == null || targets.Count == 0)
            {
                return false;
            }

            float scanRadius = Props.scanRadius;
            int maxDistSq = (int)(scanRadius * scanRadius);
            IntVec3 center = parent.Position;

            foreach (IAttackTarget target in targets)
            {
                Thing thing = target.Thing;
                if (thing == null || !thing.Spawned)
                {
                    continue;
                }

                if (IntVec3Utility.DistanceToSquared(center, thing.Position) > maxDistSq)
                {
                    continue;
                }

                // ignoreHives: false, canBeFogged: true (an enemy shooting from the fog still counts)
                if (GenHostility.IsActiveThreatTo(target, faction, false, true))
                {
                    return true;
                }
            }

            return false;
        }

        // The vanilla string shows raw hit points (an enormous number here): replace it.
        public override string CompInspectStringExtra()
        {
            return (Active ? "OP_ShieldStatusActive" : "OP_ShieldStatusStandby").Translate().ToString();
        }

        // The vanilla hit point gizmo is meaningless for a practically unbreakable dome.
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            yield break;
        }
    }
}
