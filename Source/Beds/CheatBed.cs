using RimWorld;
using Verse;

namespace DivineBedMod
{
    // Namespace kept from the 1.6 assembly because Defs reference these classes by name.
    public class CompProperties_CheatBed : CompProperties
    {
        public CompProperties_CheatBed()
        {
            this.compClass = typeof(CompCheatBed);
        }
    }

    public class CompCheatBed : ThingComp
    {
        // Rare tick (every 250 ticks) when the Def uses <tickerType>Rare</tickerType>.
        public override void CompTickRare()
        {
            base.CompTickRare();
            RestoreNeeds();
        }

        // Fallback for <tickerType>Normal</tickerType>.
        public override void CompTick()
        {
            base.CompTick();
            if (this.parent.IsHashIntervalTick(250))
            {
                RestoreNeeds();
            }
        }

        private void RestoreNeeds()
        {
            if (this.parent is Building_Bed bed)
            {
                foreach (Pawn pawn in bed.CurOccupants)
                {
                    if (pawn?.needs == null) continue;

                    if (pawn.needs.food != null)
                        pawn.needs.food.CurLevelPercentage = 1f;

                    if (pawn.needs.comfort != null)
                        pawn.needs.comfort.CurLevelPercentage = 1f;

                    if (pawn.needs.rest != null)
                        pawn.needs.rest.CurLevelPercentage = 1f;
                }
            }
        }
    }
}
