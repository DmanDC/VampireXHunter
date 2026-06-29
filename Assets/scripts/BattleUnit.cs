using UnityEngine;

public class BattleUnit : MonoBehaviour
{
    public Animator animator;
    public float moveSpeed = 5f;

    public string unitName;
    public int maxHP;
    public int currentHP;

    public int maxMP;
    public int currentMP;
    public int attack;

    public SkillData[] skills;

    private Vector3 startPosition;

    private void Awake()
    {
        startPosition = transform.position;
    }

    public void SetupEnemy(EnemyData data)
    {
        unitName = data.enemyName;

        maxHP = data.maxHP;
        currentHP = data.maxHP;

        maxMP = data.maxMP;
        currentMP = data.maxMP;

        attack = data.attack;
        skills = data.skills;
    }

    public void SetupPlayer(int hp, int mp, int atk, SkillData[] playerSkills)
    {
        unitName = "Player";

        maxHP = hp;
        currentHP = hp;

        maxMP = mp;
        currentMP = mp;

        attack = atk;
        skills = playerSkills;
    }

    public void PlaySkillAnimation(SkillData skill)
    {
        if (animator != null && !string.IsNullOrEmpty(skill.animationTriggerName))
        {
            animator.SetTrigger(skill.animationTriggerName);
        }
    }
    public void PlayRunAnimation(float directionX)
    {
        if (animator == null) return;

        if (directionX > 0)
        {
            Debug.Log("Trying to play RunRight");

            animator.SetTrigger("RunRight");
        }
        else
            animator.SetTrigger("RunLeft");
    }
    public Vector3 GetStartPosition()
    {
        return startPosition;
    }
    public void SetRunningRight(bool value)
    {
        if (animator == null)
        {
            Debug.LogError(gameObject.name + " animator is missing");
            return;
        }

        Debug.Log(gameObject.name + " SetRunningRight: " + value);

        animator.SetBool("isRunningRight", value);
        animator.SetBool("isRunningLeft", false);
    }

    public void SetRunningLeft(bool value)
    {
        if (animator == null)
        {
            Debug.LogError(gameObject.name + " animator is missing");
            return;
        }

        Debug.Log(gameObject.name + " SetRunningLeft: " + value);

        animator.SetBool("isRunningLeft", value);
        animator.SetBool("isRunningRight", false);
    }

    public void StopRunning()
    {
        if (animator == null)
        {
            Debug.LogError(gameObject.name + " animator is missing");
            return;
        }

        Debug.Log(gameObject.name + " StopRunning");

        animator.SetBool("isRunningLeft", false);
        animator.SetBool("isRunningRight", false);
    }
}
