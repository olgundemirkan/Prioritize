using System;
using System.Collections.Concurrent;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Prioritize.HarmonyPatches;

[HarmonyPatch(typeof(WorkGiver_Scanner), nameof(WorkGiver_Scanner.Prioritized), MethodType.Getter)]
public class WorkGiver_Scanner_Prioritized
{
    private static readonly ConcurrentDictionary<Type, bool> OverridesGlobalThingsCache = new();

    public static bool Prefix(WorkGiver_Scanner __instance, ref bool __result)
    {
        if (__instance.def == null)
        {
            return true;
        }

        // Put scanners into JobGiver_Work's prioritized branch so GetPriority is honored.
        // In 1.7 that branch calls listerThings.ThingsMatching(PotentialWorkThingRequest) when
        // PotentialWorkThingsGlobal returns null, which throws for scanners that never define a
        // thing request (e.g. WorkGiver_Fish). Only force it on when that cannot happen.
        if (!__instance.def.scanThings ||
            !__instance.PotentialWorkThingRequest.IsUndefined ||
            OverridesGlobalThings(__instance.GetType()))
        {
            __result = true;
            return false;
        }

        // Fall back to the vanilla getter for the remaining scanners.
        return true;
    }

    private static bool OverridesGlobalThings(Type type)
    {
        return OverridesGlobalThingsCache.GetOrAdd(type, static t =>
        {
            var method = t.GetMethod(nameof(WorkGiver_Scanner.PotentialWorkThingsGlobal),
                BindingFlags.Instance | BindingFlags.Public, null, [typeof(Pawn)], null);
            return method != null && method.DeclaringType != typeof(WorkGiver_Scanner);
        });
    }
}
