using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartupManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField nameInput;
    public TMP_Text errorText;
    public GameObject inputPanel; // UI panel
    private const string KEY_LEVELS = "levels_unlocked";

    [Header("Next Scene")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private const string KEY_NAME = "player_name";

    void Start()
    {
        // If player already has a saved nickname → go to Main Menu
        if (PlayerPrefs.HasKey(KEY_NAME))
        {
            SceneManager.LoadScene(mainMenuScene);
        }
        else
        {
            // Show input UI for entering nickname
            inputPanel.SetActive(true);

            if (errorText != null)
                errorText.text = "";
        }

        // If it's the first run, initialize progress
        if (!PlayerPrefs.HasKey(KEY_LEVELS))
        {
            PlayerPrefs.SetInt(KEY_LEVELS, 1); // only Level 1 unlocked
            PlayerPrefs.Save();
            Debug.Log("Initialized progress: only Level 1 unlocked");
        }
        
    }

    public void ConfirmName()
    {
        string playerName = nameInput.text.Trim();

        if (string.IsNullOrEmpty(playerName))
        {
            if (errorText != null)
                errorText.text = "Please enter a nickname!";
            return;
        }

        // Save nickname
        PlayerPrefs.SetString(KEY_NAME, playerName);
        PlayerPrefs.Save();

        // Go to Main Menu
        SceneManager.LoadScene(mainMenuScene);
    }

    // To reset saved nickname
    [ContextMenu("Clear Saved Name")]
    private void ClearSavedName()
    {
        PlayerPrefs.DeleteKey(KEY_NAME);
        PlayerPrefs.Save();
        Debug.Log("Nickname cleared.");
    }
}
