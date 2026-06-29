using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleDataHolder : MonoBehaviour
{
    public static EnemyData selectedEnemy;

    public static int playerHP;
    public static int playerMP;
    public static int playerAttack;
    public static SkillData[] playerSkills;
    public static string sceneAfterWin;
    public static bool deleteEnemyAfterWin;
    public static string defeatedEnemyID;
}
