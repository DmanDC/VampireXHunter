using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.UI.CanvasScaler;

public class BattleManager : MonoBehaviour
{
    public TMP_Text playerHPText;
    public TMP_Text enemyHPText;
    public TMP_Text statusText;

    public Transform playerSpawnPoint;
    public Transform enemySpawnPoint;

    public GameObject playerBattlePrefab;

    private BattleUnit playerUnit;
    private BattleUnit enemyUnit;

    public DisplayBars playerUI;
    public DisplayBars enemyUI;

    private bool playerTurn = true;
    private bool battleOver = false;

    void Start()
    {
        SpawnUnits();
        playerUI.SetUnit(playerUnit);
        enemyUI.SetUnit(enemyUnit);
        UpdateUI();

        
    }

    void SpawnUnits()
    {
        GameObject playerObject = Instantiate(playerBattlePrefab, playerSpawnPoint.position, Quaternion.identity);
        playerUnit = playerObject.GetComponent<BattleUnit>();

        playerUnit.SetupPlayer(
     BattleDataHolder.playerHP,
     BattleDataHolder.playerMP,
     BattleDataHolder.playerAttack,
     BattleDataHolder.playerSkills
 );

        EnemyData enemyData = BattleDataHolder.selectedEnemy;

        if (enemyData != null && enemyData.battlePrefab != null)
        {
            GameObject enemyObject = Instantiate(enemyData.battlePrefab, enemySpawnPoint.position, Quaternion.identity);
            enemyUnit = enemyObject.GetComponent<BattleUnit>();
            enemyUnit.SetupEnemy(enemyData);
        }
    }

    public void OnSkillButton1()
    {
        Debug.Log("Skill Button 1 clicked");
        StartCoroutine(UsePlayerSkill(0));
    }

    public void OnSkillButton2()
    {
        StartCoroutine(UsePlayerSkill(1));
    }

    public void OnSkillButton3()
    {
        StartCoroutine(UsePlayerSkill(2));
    }

    IEnumerator UsePlayerSkill(int skillIndex)
    {
        if (!playerTurn || battleOver) yield break;
        if (playerUnit == null || enemyUnit == null) yield break;
        if (playerUnit.skills == null) yield break;
        if (skillIndex < 0 || skillIndex >= playerUnit.skills.Length) yield break;

        SkillData chosenSkill = playerUnit.skills[skillIndex];
        if (chosenSkill == null) yield break;

        if (playerUnit.currentMP < chosenSkill.mpCost)
        {
            statusText.text = "Not enough MP!";
            yield break;
        }

        playerUnit.currentMP -= chosenSkill.mpCost;

        if (playerUnit.currentMP < 0)
            playerUnit.currentMP = 0;

        UpdateUI();

        playerTurn = false;
        statusText.text = "Player used " + chosenSkill.skillName + "!";

        if (chosenSkill.moveToTarget)
        {
            Vector3 targetPosition = GetPositionNearTarget(
                playerUnit.transform.position,
                enemyUnit.transform.position,
                chosenSkill.stopDistance
            );

            float direction = enemyUnit.transform.position.x - playerUnit.transform.position.x;

            if (direction > 0)
                playerUnit.SetRunningRight(true);
            else
                playerUnit.SetRunningLeft(true);

            yield return StartCoroutine(
                MoveUnitToPosition(playerUnit.transform, targetPosition, playerUnit.moveSpeed)
            );

            playerUnit.StopRunning();
        }

        playerUnit.PlaySkillAnimation(chosenSkill);

        yield return new WaitForSeconds(chosenSkill.animationLength);
        ;

        enemyUnit.currentHP -= chosenSkill.power;

        if (enemyUnit.currentHP < 0)
            enemyUnit.currentHP = 0;

        UpdateUI();

        if (enemyUnit.currentHP <= 0)
{
    battleOver = true;
    statusText.text = enemyUnit.unitName + " was defeated!";

    if (BattleDataHolder.deleteEnemyAfterWin)
    {
        DefeatedEnemyTracker.MarkDefeated(BattleDataHolder.defeatedEnemyID);
    }

    yield return new WaitForSeconds(1f);

    if (!string.IsNullOrEmpty(BattleDataHolder.sceneAfterWin))
        SceneManager.LoadScene(BattleDataHolder.sceneAfterWin);
    else
        SceneManager.LoadScene("Overworld");

    yield break;
}

        if (chosenSkill.moveToTarget)
        {
            Vector3 returnPosition = playerUnit.GetStartPosition();

            float direction = returnPosition.x - playerUnit.transform.position.x;

            if (direction > 0)
                playerUnit.SetRunningRight(true);
            else
                playerUnit.SetRunningLeft(true);

            yield return StartCoroutine(
                MoveUnitToPosition(playerUnit.transform, returnPosition, playerUnit.moveSpeed)
            );

            playerUnit.StopRunning();
        }

        yield return StartCoroutine(EnemyTurn());
    }

    IEnumerator EnemyTurn()
    {
        yield return new WaitForSeconds(1f);

        SkillData enemySkill = enemyUnit.skills[
            Random.Range(0, enemyUnit.skills.Length)
        ];

        if (enemySkill == null)
            yield break;

        statusText.text = enemyUnit.unitName + " used " + enemySkill.skillName + "!";

        Vector3 enemyStartPosition = enemyUnit.GetStartPosition();

        // MOVE TO PLAYER
        if (enemySkill.moveToTarget)
        {
            Vector3 targetPosition = GetPositionNearTarget(
                enemyUnit.transform.position,
                playerUnit.transform.position,
                enemySkill.stopDistance
            );

            float direction =
                playerUnit.transform.position.x -
                enemyUnit.transform.position.x;

            if (direction > 0)
                enemyUnit.SetRunningRight(true);
            else
                enemyUnit.SetRunningLeft(true);

            yield return StartCoroutine(
                MoveUnitToPosition(
                    enemyUnit.transform,
                    targetPosition,
                    enemyUnit.moveSpeed
                )
            );

            enemyUnit.StopRunning();
        }

        // ATTACK
        enemyUnit.PlaySkillAnimation(enemySkill);

        yield return new WaitForSeconds(enemySkill.animationLength);

        // DAMAGE PLAYER
        playerUnit.currentHP -= enemySkill.power;

        if (playerUnit.currentHP < 0)
            playerUnit.currentHP = 0;

        UpdateUI();

        yield return new WaitForSeconds(0.3f);

        // RETURN TO START POSITION
        if (enemySkill.moveToTarget)
        {
            float returnDirection =
                enemyStartPosition.x -
                enemyUnit.transform.position.x;

            if (returnDirection > 0)
                enemyUnit.SetRunningRight(true);
            else
                enemyUnit.SetRunningLeft(true);

            yield return StartCoroutine(
                MoveUnitToPosition(
                    enemyUnit.transform,
                    enemyStartPosition,
                    enemyUnit.moveSpeed
                )
            );

            enemyUnit.StopRunning();
        }

        yield return new WaitForSeconds(0.5f);

        if (playerUnit.currentHP <= 0)
        {
            battleOver = true;
            statusText.text = "Player was defeated!";

            FindObjectOfType<EndGameManager>().ShowGameOver();

            yield break;
        }
        else
        {
            playerTurn = true;
            statusText.text = "Choose a skill.";
        }
    }

    IEnumerator MoveUnitToPosition(Transform unitTransform, Vector3 targetPosition, float speed)
    {
        while (Vector3.Distance(unitTransform.position, targetPosition) > 0.05f)
        {
            unitTransform.position = Vector3.MoveTowards(
                unitTransform.position,
                targetPosition,
                speed * Time.deltaTime
            );

            yield return null;
        }

        unitTransform.position = targetPosition;
    }

    Vector3 GetPositionNearTarget(Vector3 attackerPos, Vector3 targetPos, float stopDistance)
    {
        Vector3 direction = (targetPos - attackerPos).normalized;
        return targetPos - direction * stopDistance;
    }

    void UpdateUI()
    {
        playerUI.UpdateHP(playerUnit.currentHP, playerUnit.maxHP);
        enemyUI.UpdateHP(enemyUnit.currentHP, enemyUnit.maxHP);
        if (playerUnit != null)
        {
            playerHPText.text = "Player HP: " + playerUnit.currentHP;
            playerUI.UpdateHP(playerUnit.currentHP, playerUnit.maxHP);
            playerUI.UpdateMP(playerUnit.currentMP);
        }

        if (enemyUnit != null)
        {
            enemyHPText.text = enemyUnit.unitName + " HP: " + enemyUnit.currentHP;
            enemyUI.UpdateHP(enemyUnit.currentHP, enemyUnit.maxHP);
        }
    }

    IEnumerator ReturnToOverworld()
    {
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("Overworld");
    }
}