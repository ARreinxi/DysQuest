using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectManager : MonoBehaviour
{
    [Header("UI References")]
    public Button[] levelButtons;
    public string mainMenuScene = "MainMenu";
    public string quizScene = "Quiz";

    private const string KEY_LEVELS = "levels_unlocked";

    void Start()
    {
        int unlockedLevels = PlayerPrefs.GetInt(KEY_LEVELS, 1); // default: only Level 1 unlocked

        // Enable/disable buttons based on progress
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;
            bool isUnlocked = levelNumber <= unlockedLevels;

            levelButtons[i].interactable = isUnlocked;

            if (isUnlocked)
            {
                int capturedLevel = levelNumber;
                levelButtons[i].onClick.AddListener(() => PlayLevel(capturedLevel));
            }
        }
    }

    public void PlayLevel(int levelNumber)
    {
        PlayerPrefs.SetInt("last_level", levelNumber);
        PlayerPrefs.Save();

        SceneManager.LoadScene(quizScene);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(mainMenuScene);
    }
}
