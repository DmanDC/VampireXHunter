using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleTrigger : MonoBehaviour
{
    private bool battleStarted = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (battleStarted) return;

        if (other.CompareTag("Player"))
        {
            battleStarted = true;

            OverworldEnemy overworldEnemy = GetComponent<OverworldEnemy>();
            PlayerStats playerStats = other.GetComponentInParent<PlayerStats>();

            if (overworldEnemy != null)
            {
                BattleDataHolder.selectedEnemy = overworldEnemy.enemyData;
                BattleDataHolder.sceneAfterWin = overworldEnemy.sceneAfterWin;
                BattleDataHolder.deleteEnemyAfterWin = overworldEnemy.deleteAfterWin;
                BattleDataHolder.defeatedEnemyID = overworldEnemy.enemyID;
            }

            if (playerStats != null)
            {
                BattleDataHolder.playerHP = playerStats.currentHP;
                BattleDataHolder.playerAttack = playerStats.attack;
                BattleDataHolder.playerSkills = playerStats.skills;
                BattleDataHolder.playerMP = playerStats.maxMP;
            }

            SceneManager.LoadScene("BattleScene");
        }
    }
}
