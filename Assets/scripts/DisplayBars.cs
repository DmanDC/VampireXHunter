using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DisplayBars : MonoBehaviour
{
    public Slider hpBar;
    public Slider mpBar;

    public Image hpFill;

    public Color highHPColor = Color.green;
    public Color midHPColor = Color.yellow;
    public Color lowHPColor = Color.red;

    public float smoothSpeed = 0.3f;

    private Coroutine hpRoutine;

    public void SetUnit(BattleUnit unit)
    {
        hpBar.maxValue = unit.maxHP;
        hpBar.value = unit.currentHP;

        UpdateHPColor(unit.currentHP, unit.maxHP);

        if(mpBar != null )
        {
            mpBar.maxValue = unit.maxMP;
            mpBar.value = unit.currentMP;
        }
    }

    public void UpdateHP(int currentHP, int maxHP)
    {
        if (hpRoutine != null)
         StopCoroutine(hpRoutine);

            hpRoutine = StartCoroutine(SmoothHPChange(currentHP, maxHP));
        

    }
        IEnumerator SmoothHPChange(int targetHP, int maxHP)
        {
            float startValue = hpBar.value;
            float elapsed = 0f;

            while (elapsed < smoothSpeed)
            {
                elapsed += Time.deltaTime;

                hpBar.value = Mathf.Lerp(startValue, targetHP, elapsed / smoothSpeed);
                UpdateHPColor((int)hpBar.value, maxHP);

                yield return null;
            }

            hpBar.value = targetHP;
            UpdateHPColor(targetHP, maxHP);
        }

        void UpdateHPColor(int currentHP, int maxHP)
        {
            if (hpFill == null) return;

            float percent = (float)currentHP / maxHP;

            if (percent > 0.5f)
                hpFill.color = highHPColor;
            else if (percent > 0.25f)
                hpFill.color = midHPColor;
            else 
                hpFill.color = lowHPColor;
        }

        public void UpdateMP(int currentMP)
    {
        if (mpBar != null)
            mpBar.value = currentMP;
    }

}
