using System.Collections;
using UnityEngine;
using TMPro;

public class ShrineUI : MonoBehaviour
{
    public static ShrineUI Instance { get; private set; }

    [Header("Interact Prompt")]
    public GameObject promptPanel;
    public TMP_Text   promptText;

    [Header("Unlock Notification")]
    public CanvasGroup unlockedGroup;
    public float       fadeDuration  = 0.8f;
    public float       holdDuration  = 2.5f;

    void Awake()
    {
        Instance = this;
        if (promptPanel   != null) promptPanel.SetActive(false);
        if (unlockedGroup != null) { unlockedGroup.alpha = 0f; unlockedGroup.gameObject.SetActive(false); }
    }

    public void ShowPrompt(string shrineName)
    {
        if (promptPanel == null) return;
        promptText.text = shrineName switch
        {
            "talk"  => "Press [E] to Talk",
            "trade" => "Press [E] to Trade",
            _       => "Press [E] to Unlock"
        };
        promptPanel.SetActive(true);
    }

    public void HidePrompt()
    {
        if (promptPanel != null) promptPanel.SetActive(false);
    }

    public void ShowUnlocked(string shrineName)
    {
        HidePrompt();
        if (unlockedGroup == null) return;
        StopAllCoroutines();
        StartCoroutine(FadeUnlocked());
    }

    IEnumerator FadeUnlocked()
    {
        unlockedGroup.gameObject.SetActive(true);

        float t = 0f;
        while (t < fadeDuration)
        {
            unlockedGroup.alpha = t / fadeDuration;
            t += Time.deltaTime;
            yield return null;
        }
        unlockedGroup.alpha = 1f;

        yield return new WaitForSeconds(holdDuration);

        t = 0f;
        while (t < fadeDuration)
        {
            unlockedGroup.alpha = 1f - (t / fadeDuration);
            t += Time.deltaTime;
            yield return null;
        }
        unlockedGroup.alpha = 0f;
        unlockedGroup.gameObject.SetActive(false);
    }
}
