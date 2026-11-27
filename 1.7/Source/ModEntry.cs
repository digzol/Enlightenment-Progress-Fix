using HarmonyLib;
using RimWorld;
using Verse;

namespace EnlightenmentProgressFix
{
    [StaticConstructorOnStartup]
    public static class ModEntry
    {
        static ModEntry()
        {
            var harmony = new Harmony(nameof(EnlightenmentProgressFix));
            EnlightenmentProgressFix_Patch.Apply(harmony);
        }

        public class EnlightenmentProgressFix_Patch
        {
            public static void Apply(Harmony harmony)
            {
                harmony.Patch(
                    original: AccessTools.Method("PsycastSynergies.MeditationSystem:IsActivelyMeditating"),
                    prefix: new HarmonyMethod(typeof(EnlightenmentProgressFix_Patch), nameof(IsActivelyMeditating_Prefix))
                );
            }

            public static bool IsActivelyMeditating_Prefix(Pawn p, ref bool __result)
            {
                try
                {
                    __result = (p?.CurJobDef == JobDefOf.Meditate ||
                                p?.CurJobDef == JobDefOf.MeditatePray) && p.pather != null && !p.pather.MovingNow;
                    return false;
                }
                catch (Exception e)
                {
                    Log.Error($"[{nameof(EnlightenmentProgressFix)}] Error in {nameof(IsActivelyMeditating_Prefix)}: {e}");
                }

                return true;
            }
        }
    }
}
