using RimWorld;

namespace OverpoweredToys
{
    /// <summary>
    /// Properties of the selective shield. Inherits every vanilla interceptor field
    /// (radius, interceptGroundProjectiles, activated, activeDuration, color, ...) and adds
    /// the settings of the enemy detector that switches the dome on.
    ///
    /// Defaults assume the vanilla interceptor rules, verified in the 1.6.9676 and 1.7.9846 assemblies:
    ///  - only projectiles whose launcher is hostile to the owner's faction are blocked
    ///    (allied and neutral launchers pass; a dead launcher is judged by its last faction);
    ///  - with interceptOutgoingProjectiles = false, shots that start inside the dome pass freely;
    ///  - a projectile without a launcher is blocked only if interceptNonHostileProjectiles = true.
    /// </summary>
    public class CompProperties_SelectiveShield : CompProperties_ProjectileInterceptor
    {
        /// <summary>Hostile units closer than this (in cells) wake the shield. Should cover enemy weapon range.</summary>
        public float scanRadius = 45f;

        /// <summary>How often (in ticks) the detector looks for hostiles while the shield is idle or active.</summary>
        public int scanIntervalTicks = 15;

        public CompProperties_SelectiveShield()
        {
            // The vanilla constructor sets compClass to CompProjectileInterceptor; override it.
            compClass = typeof(CompSelectiveShield);
        }
    }
}
