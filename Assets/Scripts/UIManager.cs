using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text remainingText; // shows "People left: X"
    public Image blackPanel; // full-screen black Image (alpha 0 initially)
    public Text endText; // initially disabled or empty

    public float fadeDuration = 0.8f;

    public void UpdateRemaining(int remaining)
    {
        if (remainingText != null)
        {
            remainingText.text = "People left: " + remaining.ToString();
        }
    }

    public void ShowWin()
    {
        if (endText != null) endText.text = "Well done! you've made it till the end!";
        if (blackPanel != null) StartCoroutine(FadeToBlackAndShowText());
    }

    private IEnumerator FadeToBlackAndShowText()
    {
        float t = 0f;
        Color c = blackPanel.color;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, t / fadeDuration);
            blackPanel.color = c;
            yield return null;
        }
        if (endText != null) endText.gameObject.SetActive(true);
    }
}