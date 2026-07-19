using UnityEngine;
using System.Collections.Generic;

public static class NearestBugFinder
{
    public static Transform FindNearest(Vector3 fromPosition, List<Transform> bugs)
    {
        Transform nearest = null;
        float bestDistSq = float.MaxValue;

        for (int i = 0; i < bugs.Count; i++)
        {
            if (bugs[i] == null) continue;
            float distSq = (bugs[i].position - fromPosition).sqrMagnitude;
            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                nearest = bugs[i];
            }
        }
        return nearest;
    }
}