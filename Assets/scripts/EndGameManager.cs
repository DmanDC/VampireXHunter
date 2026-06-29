using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject gameCompletePanel;

    public string restartSceneName = "Overworld";
    public string mainMenuSceneName = "MainMenu";

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (gameCompletePanel != null)
            gameCompletePanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void ShowGameComplete()
    {
        if (gameCompletePanel != null)
            gameCompletePanel.SetActive(true);
    }

    public void RestartGame()
    {
        ResetGameData();
        SceneManager.LoadScene(restartSceneName);
    }

    public void GoToMainMenu()
    {
        ResetGameData();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    void ResetGameData()
    {
        BattleDataHolder.selectedEnemy = null;
        BattleDataHolder.playerHP = 0;
        BattleDataHolder.playerMP = 0;
        BattleDataHolder.playerAttack = 0;
        BattleDataHolder.playerSkills = null;

        BattleDataHolder.sceneAfterWin = "";
        BattleDataHolder.deleteEnemyAfterWin = false;
        BattleDataHolder.defeatedEnemyID = "";
    }
}
