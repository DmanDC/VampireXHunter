using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneManager : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    public string[] dialogueLines;
    public float dialogueTime = 2f;

    public CutsceneMove[] moves;

    public bool moveCharactersAtSameTime = false;

    public bool startBattleAtEnd = false;
    public EnemyData battleEnemy;

    public string battleSceneName = "BattleScene";

    public MonoBehaviour playerMovementScript;

    public float typingSpeed = 0.03f;
    private bool isTyping = false;
    private bool skipLine = false;

    public PlayerStats playerStats;

    public string sceneAfterBattle = "Overworld";
    public bool deleteEnemyAfterBattle = false;
    public string enemyIDAfterBattle;

    public bool loadSceneAfterDialogue = false;
    public string nextSceneName;

    public bool showGameCompleteAtEnd = false;
    public void StartCutscene()
    {
        StartCoroutine(PlayCutscene());
    }

    IEnumerator PlayCutscene()
    {
        // FORCE PANEL BACK ON
        dialoguePanel.SetActive(true);

        // FORCE TEXT BACK ON
        dialogueText.gameObject.SetActive(true);

        // CLEAR OLD TEXT
        dialogueText.text = "";

        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        Coroutine dialogue = StartCoroutine(ShowDialogueLines());

        Coroutine movement = null;

        if (moves != null && moves.Length > 0)
        {
            if (moveCharactersAtSameTime)
                movement = StartCoroutine(MoveAllCharacters());
            else
                movement = StartCoroutine(MoveCharactersOneAtATime());
        }

        yield return dialogue;

        if (movement != null)
            yield return movement;
        yield return movement;

        

        if (playerMovementScript != null)
            playerMovementScript.enabled = true;

        if (showGameCompleteAtEnd)
        {
            FindObjectOfType<EndGameManager>().ShowGameComplete();
        }

        if (loadSceneAfterDialogue && !string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }

        if (startBattleAtEnd)
        {

            BattleDataHolder.selectedEnemy = battleEnemy;

            BattleDataHolder.playerHP = playerStats.currentHP;
            BattleDataHolder.playerMP = playerStats.currentMP;
            BattleDataHolder.playerAttack = playerStats.attack;
            BattleDataHolder.playerSkills = playerStats.skills;

            SceneManager.LoadScene(battleSceneName);
            BattleDataHolder.selectedEnemy = battleEnemy;

            BattleDataHolder.sceneAfterWin = sceneAfterBattle;
            BattleDataHolder.deleteEnemyAfterWin = deleteEnemyAfterBattle;
            BattleDataHolder.defeatedEnemyID = enemyIDAfterBattle;
        }


    }

    IEnumerator ShowDialogueLines()
    {
        foreach (string line in dialogueLines)
        {
            yield return StartCoroutine(TypeLine(line));

            // wait for player input
            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0));
        }
    }

    IEnumerator TypeLine(string line)
    {
        dialogueText.text = "";
        isTyping = true;
        skipLine = false;

        foreach (char letter in line)
        {
            if (skipLine)
            {
                dialogueText.text = line;
                break;
            }

            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    IEnumerator MoveCharactersOneAtATime()
    {
        foreach (CutsceneMove move in moves)
        {
            yield return StartCoroutine(MoveCharacterPath(move));
        }
    }

    IEnumerator MoveCharacterPath(CutsceneMove move)
    {
        Debug.Log("MoveCharacterPath started");

        if (move.character == null)
        {
            Debug.LogError("Move has no character assigned");
            yield break;
        }

        if (move.path == null || move.path.Length == 0)
        {
            Debug.LogError("Move has no path points");
            yield break;
        }

        foreach (Transform point in move.path)
        {
            if (point == null)
            {
                Debug.LogError("A path point is empty");
                continue;
            }

            Debug.Log("Moving " + move.character.name + " to " + point.name);

            yield return StartCoroutine(
                MoveCharacter(move.character, point.position, move.speed)
            );
        }
    }

    IEnumerator MoveAllCharacters()
    {
        bool stillMoving = true;
        int[] pathIndexes = new int[moves.Length];

        while (stillMoving)
        {
            stillMoving = false;

            for (int i = 0; i < moves.Length; i++)
            {
                CutsceneMove move = moves[i];

                if (move.character == null || move.path == null || move.path.Length == 0)
                    continue;

                if (pathIndexes[i] >= move.path.Length)
                {
                    StopMoveAnimation(move.character);
                    continue;
                }

                Transform targetPoint = move.path[pathIndexes[i]];

                if (targetPoint == null)
                    continue;

                Vector3 target = targetPoint.position;

                if (Vector3.Distance(move.character.position, target) > 0.05f)
                {
                    SetMoveAnimation(move.character, target);

                    move.character.position = Vector3.MoveTowards(
                        move.character.position,
                        target,
                        move.speed * Time.deltaTime
                    );

                    stillMoving = true;
                }
                else
                {
                    move.character.position = target;
                    pathIndexes[i]++;
                }
            }

            yield return null;
        }

        foreach (CutsceneMove move in moves)
        {
            if (move.character != null)
                StopMoveAnimation(move.character);
        }
    }

    IEnumerator MoveCharacter(Transform character, Vector3 target, float speed)
    {
        while (Vector3.Distance(character.position, target) > 0.05f)
        {
            SetMoveAnimation(character, target);

            character.position = Vector3.MoveTowards(
                character.position,
                target,
                speed * Time.deltaTime
            );

            yield return null;
        }

        character.position = target;
        StopMoveAnimation(character);
    }

    void SetMoveAnimation(Transform character, Vector3 target)
    {
        Animator animator = character.GetComponent<Animator>();
        if (animator == null) return;

        Vector3 direction = (target - character.position).normalized;

        animator.SetBool("isMoving", true);
        animator.SetFloat("moveX", direction.x);
        animator.SetFloat("moveY", direction.y);
        animator.SetFloat("lastMoveX", direction.x);
        animator.SetFloat("lastMoveY", direction.y);
    }

    void StopMoveAnimation(Transform character)
    {
        Animator animator = character.GetComponent<Animator>();
        if (animator == null) return;

        animator.SetBool("isMoving", false);
    }
    void Update()
    {
        if (isTyping && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            skipLine = true;
        }
    }


}
