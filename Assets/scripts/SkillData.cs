using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkill", menuName = "RPG/Skill Data")]
public class SkillData : ScriptableObject
{
    public string skillName;
    public int power;
    public string animationTriggerName;

    public bool moveToTarget;
    public float stopDistance = 1f;

    public float animationLength = 0.5f;

    public int mpCost;
}
