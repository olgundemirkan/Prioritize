using HarmonyLib;
using Verse;

namespace Prioritize.HarmonyPatches;

[HarmonyPatch(typeof(Game), nameof(Game.FinalizeInit))]
public class Game_FinalizeInit
{
    public static void Prefix(Game __instance)
    {
        var save = __instance.GetComponent<PSaveData>();
        if (save == null)
        {
            Log.Message(
                "FinalizeInit called but no Prioritize mod save loaded, Probably new game start, or bug. (Should be harmless message)");
            save = new PSaveData(__instance);
            __instance.components.Add(save);
            MainMod.save = save;
            return;
        }

        MainMod.save = save;
        save.ClearUnusedThingPriority();
    }
}
