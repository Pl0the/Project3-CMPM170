using System.Collections;
using UnityEngine;
using TMPro;

public class IntroSequence : MonoBehaviour
{
    public TMP_Text introText;
    public CameraIntroZoom cameraZoom;
    [TextArea] public string message = "GRAB THE PURPLE KEY AND RETURN TO THE START TO EXIT\nUSE THE ARROW KEYS TO MOVE AND COLLECT OXYGEN TO SURVIVE ALONG THE WAY\nRED ARROWS FLIP GRAVITY";
    public float secondsPerLetter = 0.04f;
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