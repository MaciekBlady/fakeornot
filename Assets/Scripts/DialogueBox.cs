using UnityEngine;

public class DialogueBox : MonoBehaviour
{
    float LifeTime = 3.0f;
    float FadeInTime = 0.2f;
    float FadeOutTime = 0.2f;

    CanvasGroup DialogueCanvas;

    public void SetText(string text)
    {
        TMPro.TextMeshProUGUI TextComponent = gameObject.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        if (TextComponent != null)
        {
            TextComponent.text = text;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DialogueCanvas = gameObject.GetComponent<CanvasGroup>();
    }

    // Update is called once per frame
    void Update()
    {
        if (LifeTime > 0.0f)
        {
            LifeTime -= Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }

        // fade in and out
        float Alpha = 1.0f;

        if (LifeTime < FadeOutTime)
        {
            Alpha = Mathf.Clamp01(LifeTime / FadeOutTime);
        }
        else if (LifeTime > (3.0f - FadeInTime))
        {
            Alpha = Mathf.Clamp01((3.0f - LifeTime) / FadeInTime);
        }
        else
        {
            Alpha = 1.0f;
        }

        if (DialogueCanvas != null)
        {
            DialogueCanvas.alpha = Alpha;
        }
    }
}
