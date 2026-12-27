using Verse;

namespace Prioritize;

public static class PriorityUtils
{
    public static float GetPriority(Thing t)
    {
        if (t == null)
        {
            return 0f;
        }

        float pr = 0;
        if (MainMod.save != null && MainMod.save.TryGetThingPriority(t, out var pri))
        {
            pr = pri;
        }

        if (t.Map != null && t.Position.InBounds(t.Map))
        {
            var mapData = PSaveData.GetPriorityMapData(t.Map);
            if (mapData != null)
            {
                pr += mapData.GetPriorityAt(t.Position);
            }
        }

        if (PrioritizeMod.Instance.Settings.UseLowerAsHighPriority)
        {
            pr = -pr;
        }

        return pr;
    }
}
