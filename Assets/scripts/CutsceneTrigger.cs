using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutsceneTrigger : MonoBehaviour
{
    public CutsceneManager cutscene;

    private bool started = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Something touched trigger: " + other.name);

        if (started) return;

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player started cutscene");

            started = true;
            cutscene.StartCutscene();
        }
    }
}
