using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text welcomeText;
    public GameObject startPopup; 

    [Header("Scene Names")]
    public string startupScene = "Startup";
    public string levelSelectScene = "LevelSelect";
    public string instructionsScene = "Instructions";
    public string quizScene = "Quiz";

    private const string KEY_NAME = "player_name"; 
    private const string KEY_LEVELS = "levels_unlocked";

    void Start()
    {
        RefreshWelcomeText();

        if (startPopup != null)
            startPopup.SetActive(false); // hide popup at start
    }

    private void RefreshWelcomeText()
    {
        if (welcomeText != null && PlayerPrefs.HasKey(KEY_NAME))
        {
            string playerName = PlayerPrefs.GetString(KEY_NAME);
            welcomeText.text = "Welcome, " + playerName + "!";
        }
    }

    public void StartGame()
    {
        int unlockedLevels = PlayerPrefs.GetInt(KEY_LEVELS, 1);

        if (unlockedLevels <= 1)
        {
            // If only Level 1 unlocked, just start it
            PlayLevel1();
        }
        else
        {
            // If multiple levels unlocked, show popup
            if (startPopup != null)
                startPopup.SetActive(true);
        }
    }

    public void PlayLevel1()
    {
        PlayerPrefs.SetInt("last_level", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene(quizScene);
    }

    public void OpenLevelSelectFromPopup()
    {
        SceneManager.LoadScene(levelSelectScene);
    }

    public void ClosePopup()
    {
        if (startPopup != null)
            startPopup.SetActive(false);
    }

    public void ChangeName()
    {
        PlayerPrefs.DeleteKey(KEY_NAME);
        PlayerPrefs.Save();
        SceneManager.LoadScene(startupScene);
    }

    public void OpenInstructions()
    {
        SceneManager.LoadScene(instructionsScene);
    }

    public void OpenLevels()
    {
        SceneManager.LoadScene(levelSelectScene);
    }

    public void QuitGame()
    {
        Debug.Log("Game Quit");
        Application.Quit();
    }

    // dev shortcut to Reset levels during testing (PRESS 'R' TO RESET PROGRESS LEVEL TO 1)
    // DELETE LATER AFTER TESTING IS DONE
    public void ResetProgress()
    {
        string playerName = PlayerPrefs.GetString(KEY_NAME, "Player");

        PlayerPrefs.DeleteAll(); // clears everything
        PlayerPrefs.SetString(KEY_NAME, playerName); // restore nickname
        PlayerPrefs.SetInt(KEY_LEVELS, 1); // only Level 1 unlocked
        PlayerPrefs.Save();

        Debug.Log("Progress reset. Nickname kept.");
        SceneManager.LoadScene("MainMenu"); // reload main menu
    }

    void Update()
    {
        // Hidden debug shortcut: Reset progress if R is pressed
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetProgress();
        }
    }
}
