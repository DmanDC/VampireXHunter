using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DefeatedEnemyTracker
{
    private static HashSet<string> defeatedEnemies = new HashSet<string>();

    public static void MarkDefeated(string enemyID)
    {
        if (!string.IsNullOrEmpty(enemyID))
            defeatedEnemies.Add(enemyID);
    }

    public static bool IsDefeated(string enemyID)
    {
        return !string.IsNullOrEmpty(enemyID) && defeatedEnemies.Contains(enemyID);
    }
}
