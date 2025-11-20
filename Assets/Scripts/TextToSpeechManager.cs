using UnityEngine;
using TMPro;
using UnityEngine.Networking;
using System.Collections;

public class TextToSpeechManager : MonoBehaviour
{
    public TMP_Text questionText;  // Assign question text to read out
    public AudioSource audioSource; // AudioSource to play the speech
    public bool ttsEnabled = true; // Allow toggling

    // For TTS
    private string ttsURL = "https://translate.google.com/translate_tts?ie=UTF-8&client=tw-ob&q={0}&tl=en";

    public void ReadQuestion()
    {
        if (!ttsEnabled) return;

        string textToRead = questionText.text;
        if (!string.IsNullOrEmpty(textToRead))
        {
            StartCoroutine(PlayTTS(textToRead));
        }
    }

    public void ToggleTTS(bool isEnabled)
    {
        ttsEnabled = isEnabled;
    }

    private IEnumerator PlayTTS(string text)
    {
        string url = string.Format(ttsURL, UnityWebRequest.EscapeURL(text));
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
                audioSource.clip = clip;
                audioSource.Play();
            }
            else
            {
                Debug.LogError("TTS Error: " + www.error);
            }
        }
    }
}
