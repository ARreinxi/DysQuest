using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using System.Linq;

public class QuizManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text questionText;
    public Button[] optionButtons;
    public TMP_Text progressText;
    public Button readAloudButton;
    public Toggle audioToggle;

    [Header("NPC Reference")]
    public Animator npcAnimator;

    [Header("Typewriter Settings")]
    public float letterDelay = 0.07f;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip[] questionAudioClips; // match each clip with the question order
    private bool audioEnabled = true;

    [Header("Quit Popup References")]
    public GameObject quitPopup; // assign QuitPopup UI panel
    public Button confirmQuitButton; // “Yes, Quit” button
    public Button cancelButton;      // “Cancel” button
    public string levelSelectScene = "LevelSelect";

    private Coroutine typingCoroutine;
    private List<Question> questions;
    private int currentQuestionIndex = 0;
    private int score = 0;

    private const string KEY_LEVELS = "levels_unlocked";
    private const int PASS_SCORE = 5;

    void Start()
    {
        int currentLevel = PlayerPrefs.GetInt("last_level", 1);
        PlayerPrefs.SetInt("last_level", currentLevel);
        PlayerPrefs.Save();

        questions = GetQuestionsForLevel(currentLevel);
        questions = questions.OrderBy(q => Random.value).ToList();

        if (audioToggle != null)
            audioToggle.onValueChanged.AddListener(ToggleAudio);

        if (readAloudButton != null)
            readAloudButton.onClick.AddListener(PlayQuestionAudio);

        DisplayQuestion();

        // === Quit Popup Setup ===
        if (quitPopup != null)
            quitPopup.SetActive(false); // hide popup at start

        if (confirmQuitButton != null)
            confirmQuitButton.onClick.AddListener(ConfirmQuit);

        if (cancelButton != null)
            cancelButton.onClick.AddListener(CloseQuitPopup);
    }

    // ================= QUIZ LOGIC =================
    void DisplayQuestion()
    {
        if (currentQuestionIndex < questions.Count)
        {
            Question q = questions[currentQuestionIndex];

            AnimateQuestionText(q.questionText);

            // Shuffle options
            string[] shuffledOptions = q.options.OrderBy(o => Random.value).ToArray();
            int newCorrectIndex = System.Array.IndexOf(shuffledOptions, q.options[q.correctIndex]);
            q.correctIndex = newCorrectIndex;
            q.options = shuffledOptions;

            for (int i = 0; i < optionButtons.Length; i++)
            {
                TMP_Text btnText = optionButtons[i].GetComponentInChildren<TMP_Text>();
                btnText.text = q.options[i];

                int choiceIndex = i;
                optionButtons[i].onClick.RemoveAllListeners();
                optionButtons[i].onClick.AddListener(() => OnAnswerSelected(choiceIndex));

                optionButtons[i].interactable = true;
            }

            progressText.text = $"{currentQuestionIndex + 1}/{questions.Count}";

            if (npcAnimator != null)
                npcAnimator.SetTrigger("Idle");

            PlayQuestionAudio();
        }
        else
        {
            EndQuiz();
        }
    }

    private void AnimateQuestionText(string fullText)
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(fullText));
    }

    private IEnumerator TypeText(string textToType)
    {
        questionText.text = "";

        foreach (char letter in textToType)
        {
            questionText.text += letter;
            yield return new WaitForSeconds(letterDelay);
        }
    }

    void OnAnswerSelected(int index)
    {
        Question q = questions[currentQuestionIndex];
        bool isCorrect = (index == q.correctIndex);

        if (npcAnimator != null)
            npcAnimator.SetTrigger(isCorrect ? "Correct" : "Incorrect");

        if (isCorrect)
            score++;

        foreach (Button btn in optionButtons)
            btn.interactable = false;

        StartCoroutine(WaitForAnimationAndNextQuestion(isCorrect));
    }

    private IEnumerator WaitForAnimationAndNextQuestion(bool isCorrect)
    {
        string stateName = isCorrect ? "Correct" : "Incorrect";
        float waitTime = GetAnimationClipLength(stateName);
        yield return new WaitForSeconds(waitTime);

        if (npcAnimator != null)
            npcAnimator.SetTrigger("Idle");

        currentQuestionIndex++;
        DisplayQuestion();
    }

    private float GetAnimationClipLength(string clipName)
    {
        if (npcAnimator == null || npcAnimator.runtimeAnimatorController == null)
            return 1f;

        foreach (AnimationClip clip in npcAnimator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName)
                return clip.length;
        }
        return 1f;
    }

    void EndQuiz()
    {
        PlayerPrefs.SetInt("last_score", score);
        PlayerPrefs.SetInt("last_total", questions.Count);

        int currentLevel = PlayerPrefs.GetInt("last_level", 1);

        if (score >= PASS_SCORE)
        {
            int unlocked = PlayerPrefs.GetInt(KEY_LEVELS, 1);
            if (unlocked == currentLevel)
                PlayerPrefs.SetInt(KEY_LEVELS, unlocked + 1);

            PlayerPrefs.SetInt("last_passed", 1);
        }
        else
        {
            PlayerPrefs.SetInt("last_passed", 0);
        }

        PlayerPrefs.Save();
        SceneManager.LoadScene("Results");
    }

    public void BackToLevelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    // ================= QUIT POPUP HANDLING =================

    // When Back button pressed
    public void OnBackButtonPressed()
    {
        if (quitPopup != null)
        {
            quitPopup.SetActive(true);
            Time.timeScale = 0f; // pause game
        }
    }

    // When player confirms quitting
    public void ConfirmQuit()
    {
        Time.timeScale = 1f;

        // Clear temporary session data (optional)
        PlayerPrefs.DeleteKey("last_score");
        PlayerPrefs.DeleteKey("last_total");
        PlayerPrefs.Save();

        SceneManager.LoadScene(levelSelectScene);
    }

    // When player cancels quitting
    public void CloseQuitPopup()
    {
        if (quitPopup != null)
            quitPopup.SetActive(false);

        Time.timeScale = 1f;
    }

    // ================= AUDIO FEATURES =================
    public void PlayQuestionAudio()
    {
        if (!audioEnabled || audioSource == null)
            return;

        if (questionAudioClips.Length > currentQuestionIndex &&
            questionAudioClips[currentQuestionIndex] != null)
        {
            audioSource.Stop();
            audioSource.clip = questionAudioClips[currentQuestionIndex];
            audioSource.Play();
        }
    }

    public void ToggleAudio(bool isOn)
    {
        audioEnabled = isOn;
        if (!audioEnabled && audioSource.isPlaying)
            audioSource.Stop();
    }

    // ================= QUESTION BANK =================
    private List<Question> GetQuestionsForLevel(int level)
    {
        switch (level)
        {
            case 1: return GetLevel1Questions();
            case 2: return GetLevel2Questions();
            case 3: return GetLevel3Questions();
            case 4: return GetLevel4Questions();
            case 5: return GetLevel5Questions();
            case 6: return GetLevel6Questions();
            case 7: return GetLevel7Questions();
            case 8: return GetLevel8Questions();
            case 9: return GetLevel9Questions();
            default: return GetLevel1Questions();
        }
    }
    private List<Question> GetLevel1Questions() => new List<Question>
    {
        new Question("Which word is spelled correctly?", new[]{"Bokk","Book","Boak","Bock"},1),
        new Question("Which word is spelled correctly?", new[]{"Catt","Cat","Kat","Cet"},1),
        new Question("Which one is an animal?", new[]{"Car","Dog","Box","Pen"},1),
        new Question("Which letter comes after A?", new[]{"C","B","D","Z"},1),
        new Question("Which one is spelled correctly?", new[]{"Hous","House","Houz","Houze"},1),
        new Question("Which word is spelled correctly?", new[]{"Frend","Friend","Frind","Freind"},1),
        new Question("Which is a fruit?", new[]{"Banana","Chair","Door","Table"},0),
        new Question("Which word is spelled correctly?", new[]{"Sckool","Skool","School","Scol"},2),
        new Question("Which one is a color?", new[]{"Blue","Ball","Book","Box"},0),
        new Question("Which word is spelled correctly?", new[]{"Gril","Girl","Gerl","Gurl"},1)
    };

    private List<Question> GetLevel2Questions() => new List<Question>
    {
        new Question("Which one is spelled correctly?", new[]{"Sun","Sunn","Sone","Suhn"},0),
        new Question("Which is a fruit?", new[]{"Apple","Chair","Car","Door"},0),
        new Question("Which word means the opposite of 'cold'?", new[]{"Hot","Wet","Dark","Tall"},0),
        new Question("Which one is an animal?", new[]{"Book","Pen","Fish","Cup"},2),
        new Question("Which one is spelled correctly?", new[]{"Watur","Water","Woter","Wator"},1),
        new Question("Which is a number?", new[]{"One","On","Won","Oan"},0),
        new Question("Which one is a shape?", new[]{"Square","Squar","Sqare","Skware"},0),
        new Question("Which one is spelled correctly?", new[]{"Milk","Milc","Mlik","Mellk"},0),
        new Question("Which one is a fruit?", new[]{"Grapes","Grass","Glass","Grate"},0),
        new Question("Which one is spelled correctly?", new[]{"Tree","Tre","Trei","Trie"},0)
    };

    private List<Question> GetLevel3Questions() => new List<Question>
    {
        new Question("What color is the sky?", new[]{"Green","Blue","Red","Pink"},1),
        new Question("Which one can fly?", new[]{"Dog","Fish","Bird","Cat"},2),
        new Question("Which word is spelled correctly?", new[]{"Rabit","Rabbit","Rabbet","Rabbitt"},1),
        new Question("Which one is a fruit?", new[]{"Carrot","Pear","Onion","Potato"},1),
        new Question("Which one is spelled correctly?", new[]{"Play","Pley","Plai","Plea"},0),
        new Question("Which one is an animal?", new[]{"Cow","Cup","Chair","Corn"},0),
        new Question("Which one is spelled correctly?", new[]{"Sleep","Sliep","Sleap","Slipe"},0),
        new Question("Which one is a number?", new[]{"Tree","Three","Thre","Thrre"},1),
        new Question("Which word is spelled correctly?", new[]{"Happy","Hapy","Happee","Happi"},0),
        new Question("Which one is spelled correctly?", new[]{"Dog","Dogg","Daug","Dag"},0)
    };

    private List<Question> GetLevel4Questions() => new List<Question>
    {
        new Question("Which one is spelled correctly?", new[]{"Rain","Rane","Rein","Rayn"},0),
        new Question("Which one is a number?", new[]{"Five","Fire","Fine","File"},0),
        new Question("Which word is spelled correctly?", new[]{"Happy","Hapy","Happee","Happi"},0),
        new Question("Which is a fruit?", new[]{"Potato","Grape","Onion","Bread"},1),
        new Question("Which one is spelled correctly?", new[]{"Bee","Bea","Bei","Bie"},0),
        new Question("Which one is spelled correctly?", new[]{"Star","Starr","Ster","Stur"},0),
        new Question("Which one is a color?", new[]{"Red","Rod","Rid","Rad"},0),
        new Question("Which one is an animal?", new[]{"Bird","Bord","Burd","Bard"},0),
        new Question("Which one is spelled correctly?", new[]{"Moon","Mon","Mune","Moun"},0),
        new Question("Which one is a fruit?", new[]{"Orange","Onrang","Oreng","Orrange"},0)
    };

    private List<Question> GetLevel5Questions() => new List<Question>
    {
        new Question("Which is a vehicle?", new[]{"Dog","Car","Book","Chair"},1),
        new Question("Which word is spelled correctly?", new[]{"Flaur","Flower","Flour","Flowr"},1),
        new Question("Which word means 'big'?", new[]{"Tall","Small","Large","Tiny"},2),
        new Question("Which one is an animal?", new[]{"Fox","Cup","Ball","Pen"},0),
        new Question("Which one is spelled correctly?", new[]{"Bred","Bread","Braid","Broud"},1),
        new Question("Which one is spelled correctly?", new[]{"Light","Ligt","Lyte","Lite"},0),
        new Question("Which one is a fruit?", new[]{"Pear","Pair","Per","Peir"},0),
        new Question("Which one is spelled correctly?", new[]{"Read","Reed","Ried","Rhead"},0),
        new Question("Which one is an animal?", new[]{"Bear","Beer","Beerre","Bair"},0),
        new Question("Which word is spelled correctly?", new[]{"Chair","Cheir","Chiar","Chare"},0)
    };

    private List<Question> GetLevel6Questions() => new List<Question>
    {
        new Question("Which word is spelled correctly?", new[]{"Tree","Tre","Trei","Trie"},0),
        new Question("Which one is a color?", new[]{"Ball","Blue","Bag","Bat"},1),
        new Question("Which one is a fruit?", new[]{"Orange","Chair","Rock","Box"},0),
        new Question("Which one can fly?", new[]{"Fish","Bird","Dog","Cat"},1),
        new Question("Which one is spelled correctly?", new[]{"World","Worl","Wourld","Werld"},0),
        new Question("Which one is an animal?", new[]{"Lion","Loin","Lyion","Lyon"},0),
        new Question("Which word means 'opposite of day'?", new[]{"Dark","Light","Blue","Sun"},0),
        new Question("Which one is spelled correctly?", new[]{"Green","Grean","Gren","Greeen"},0),
        new Question("Which one is a number?", new[]{"Seven","Sevan","Sevn","Saven"},0),
        new Question("Which one is spelled correctly?", new[]{"Smile","Smil","Smyel","Smyle"},0)
    };

    private List<Question> GetLevel7Questions() => new List<Question>
    {
        new Question("Which one is spelled correctly?", new[]{"Table","Tabel","Tabal","Taible"},0),
        new Question("Which one is spelled correctly?", new[]{"Light","Ligt","Lite","Lyte"},0),
        new Question("Which one is a fruit?", new[]{"Car","Pear","Chair","Door"},1),
        new Question("Which one is an animal?", new[]{"Fish","Rock","Book","Ball"},0),
        new Question("Which one is spelled correctly?", new[]{"Read","Reed","Ried","Rhead"},0),
        new Question("Which one is spelled correctly?", new[]{"Tiger","Tyger","Tigar","Teger"},0),
        new Question("Which one is spelled correctly?", new[]{"Dream","Dreem","Dreim","Driem"},0),
        new Question("Which one is a fruit?", new[]{"Apple","Aple","Appl","Aplee"},0),
        new Question("Which one is spelled correctly?", new[]{"Happy","Hapy","Happee","Happi"},0),
        new Question("Which one is spelled correctly?", new[]{"Cloud","Clowd","Claud","Claod"},0)
    };

    private List<Question> GetLevel8Questions() => new List<Question>
    {
        new Question("Which one is spelled correctly?", new[]{"Mouse","Mous","Mause","Mouce"},0),
        new Question("Which one is a fruit?", new[]{"Chair","Mango","Bag","Cup"},1),
        new Question("Which one is spelled correctly?", new[]{"Small","Smal","Smol","Smaal"},0),
        new Question("Which one is an animal?", new[]{"Apple","Lion","Cup","Car"},1),
        new Question("Which one is spelled correctly?", new[]{"Teacher","Teecher","Techer","Teachar"},0),
        new Question("Which one is spelled correctly?", new[]{"Garden","Gardin","Gardon","Gardun"},0),
        new Question("Which one is a fruit?", new[]{"Lemon","Lemen","Lemin","Leemon"},0),
        new Question("Which one is spelled correctly?", new[]{"Jump","Jum","Jomp","Jem"},0),
        new Question("Which one is spelled correctly?", new[]{"Window","Windo","Windoe","Wendow"},0),
        new Question("Which one is spelled correctly?", new[]{"Happy","Hapy","Happee","Happi"},0)
    };

    private List<Question> GetLevel9Questions() => new List<Question>
    {
        new Question("Which one is spelled correctly?", new[]{"School","Skool","Sckool","Schoool"},0),
        new Question("Which one is a fruit?", new[]{"Tomato","Table","Chair","Book"},0),
        new Question("Which one can fly?", new[]{"Bird","Fish","Cat","Dog"},0),
        new Question("Which one is spelled correctly?", new[]{"Friend","Frend","Freind","Frind"},0),
        new Question("Which one is spelled correctly?", new[]{"Teacher","Teecher","Techer","Teachar"},0),
        new Question("Which one is spelled correctly?", new[]{"Flower","Flour","Flowr","Flaur"},0),
        new Question("Which one is a fruit?", new[]{"Pineapple","Pinapple","Pineapl","Painapple"},0),
        new Question("Which one is spelled correctly?", new[]{"Elephant","Eliphant","Elefant","Elaphant"},0),
        new Question("Which one is spelled correctly?", new[]{"Chocolate","Choclate","Chocolat","Choclat"},0),
        new Question("Which one is spelled correctly?", new[]{"Rainbow","Rainbo","Raynbow","Rainbou"},0)
    };
}

[System.Serializable]
public class Question
{
    public string questionText;
    public string[] options;
    public int correctIndex;

    public Question(string text, string[] choices, int correct)
    {
        questionText = text;
        options = choices;
        correctIndex = correct;
    }
}
