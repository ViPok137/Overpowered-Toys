using RimWorld;
using Verse;

namespace OverpoweredToys
{
    /// <summary>
    /// Vanilla gun turret that keeps a constant shot interval across bursts and targets.
    ///
    /// Facts verified in the 1.6 and 1.7 assemblies:
    ///  - inside a burst, shots are exactly ticksBetweenBurstShots (3) ticks apart (Verb.VerbTick);
    ///  - Building_TurretGun.Tick never re-validates the target while a burst is running, so bursts are
    ///    kept short (burstShotCount = 20, see the Def) instead of endless: an endless burst would keep
    ///    shooting a downed enemy and ignore new threats;
    ///  - after a burst the vanilla turret looks for the next target only on IsHashIntervalTick(15),
    ///    which would add up to 15 idle ticks.
    ///
    /// This class closes that gap: after a burst ends it calls TryStartShootSomething(true) on the first
    /// tick that is at least 3 ticks after the last shot. A burst that ended by shot count therefore
    /// continues exactly 3 ticks later, and a burst that ended because the target was lost restarts
    /// immediately on the next valid target.
    /// </summary>
    public class Building_OPShieldTurret : Building_TurretGun
    {
        private const int MinTicksBetweenShots = 3;

        // Runtime only (recomputed every tick).
        private bool wasBursting;
        private bool restartPending;

        protected override void Tick()
        {
            base.Tick();

            Verb verb = AttackVerb;
            if (verb == null)
            {
                wasBursting = false;
                restartPending = false;
                return;
            }

            bool bursting = verb.Bursting;

            if (wasBursting && !bursting)
            {
                restartPending = true;
            }
            wasBursting = bursting;

            if (!restartPending)
            {
                return;
            }

            if (bursting || !Spawned || !Active)
            {
                // Another burst already started (vanilla poll), or the turret cannot shoot: nothing to restart.
                restartPending = false;
                return;
            }

            if (GenTicks.TicksGame - verb.LastShotTick >= MinTicksBetweenShots)
            {
                restartPending = false;
                TryStartShootSomething(true);
            }
        }
    }
}
