using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OverworldEnemy : MonoBehaviour
{
    public string enemyID;
    public EnemyData enemyData;

    public string sceneAfterWin = "Overworld";
    public bool deleteAfterWin = true;

    private void Start()
    {
        if (DefeatedEnemyTracker.IsDefeated(enemyID))
        {
            gameObject.SetActive(false);
        }
    }
}
