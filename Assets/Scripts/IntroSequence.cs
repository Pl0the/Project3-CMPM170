using System.Collections;
using UnityEngine;
using TMPro;

public class IntroSequence : MonoBehaviour
{
    public TMP_Text introText;
    public CameraIntroZoom cameraZoom;
    [TextArea] public string message = "GRAB THE PURPLE KEY\nAND RETURN TO THE START\nTO EXIT";
    public float secondsPerLetter = 0.07f;
    public float holdAfterTyping = 1.5f;
    public float startDelay = 0.5f;
    public AudioSource blip;

    void Start()
    {
        Time.timeScale = 0f;
        introText.text = "";
        introText.gameObject.SetActive(true);
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        yield return new WaitForSecondsRealtime(startDelay);

        foreach (char c in message)
        {
            introText.text += c;
            if (blip != null && c != ' ' && c != '\n') blip.Play();
            yield return new WaitForSecondsRealtime(secondsPerLetter);
        }

        yield return new WaitForSecondsRealtime(holdAfterTyping);

        introText.gameObject.SetActive(false);

        if (cameraZoom != null)
            yield return StartCoroutine(cameraZoom.Play());

        Time.timeScale = 1f;
    }
}