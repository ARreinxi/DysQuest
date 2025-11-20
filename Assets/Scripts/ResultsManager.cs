using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ResultsManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text resultText;
    public Button RetryButton;
    public Button NextButton;
    public Button BackToLevels;
    public TMP_Text ContinueText; 

    private const string KEY_LEVELS = "levels_unlocked";
    private const int TOTAL_LEVELS = 9; // total number of levels

    void Start()
    {
        int score = PlayerPrefs.GetInt("last_score", 0);
        int total = PlayerPrefs.GetInt("last_total", 1);
        int currentLevel = PlayerPrefs.GetInt("last_level", 1);
        int levelsUnlocked = PlayerPrefs.GetInt(KEY_LEVELS, 1);
        int passed = PlayerPrefs.GetInt("last_passed", 0);

        Debug.Log($"ResultsManager: Level={currentLevel}, Score={score}/{total}, Passed={passed}, LevelsUnlocked={levelsUnlocked}");

        // Default result text
        resultText.text = $"You scored {score}/{total}\n\n";

        // Determine NextButton state and result messages
        if (passed == 1)
        {
            if (currentLevel >= TOTAL_LEVELS)
            {
                resultText.text += "Congratulations! You've completed the final level!\n\n";
                resultText.text += "You've done wonderfully! Keep using your reading superpowers!";
                SetButtonState(NextButton, false, "All Levels Complete");
            }
            else
            {
                resultText.text += $"Level {currentLevel} Completed!\n\n";

                // Positive messages per level
                resultText.text += GetPositiveMessage(currentLevel);

                SetButtonState(NextButton, true, "Next Level");

                // Update levels unlocked if necessary
                if (levelsUnlocked <= currentLevel)
                {
                    PlayerPrefs.SetInt(KEY_LEVELS, currentLevel + 1);
                    PlayerPrefs.Save();
                }
            }
        }
        else
        {
            resultText.text += "Try Again!\n\n";
            resultText.text += "Don't give up! You can do it, every try makes you stronger!";
            SetButtonState(NextButton, false, "Next (Locked)");
        }

        // Button setup
        RetryButton.onClick.RemoveAllListeners();
        RetryButton.onClick.AddListener(() => SceneManager.LoadScene("Quiz"));

        NextButton.onClick.RemoveAllListeners();
        NextButton.onClick.AddListener(() =>
        {
            if (!NextButton.interactable) return;

            int nextLevel = currentLevel + 1;
            PlayerPrefs.SetInt("last_level", nextLevel);
            PlayerPrefs.Save();
            SceneManager.LoadScene("Quiz");
        });

        BackToLevels.onClick.RemoveAllListeners();
        BackToLevels.onClick.AddListener(() => SceneManager.LoadScene("LevelSelect"));
    }

    private void SetButtonState(Button button, bool enabled, string label)
    {
        button.interactable = enabled;

        var colors = button.colors;
        colors.normalColor = enabled ? Color.white : new Color(0.7f, 0.7f, 0.7f, 1f);
        button.colors = colors;

        if (ContinueText != null)
            ContinueText.text = label;
    }

    private string GetPositiveMessage(int level)
    {
        // Add unique encouraging messages per level
        switch (level)
        {
            case 1: return "Great start! Keep going!";
            case 2: return "Awesome! You're getting better each time!";
            case 3: return "Fantastic! Keep practicing and learning!";
            case 4: return "Well done! Your reading skills are improving!";
            case 5: return "Excellent! Keep using your super reading powers!";
            case 6: return "Amazing! You're mastering these words!";
            case 7: return "Great job! Keep up the momentum!";
            case 8: return "Outstanding! You're nearly at the top!";
            case 9: return "Congratulations! You've completed all levels!";
            default: return "Good job! Keep going!";
        }
    }
}
