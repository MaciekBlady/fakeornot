using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PhoneNotification : MonoBehaviour
{
    public Action OnClosed;

    [SerializeField] 
    private TextMeshProUGUI Message;
    
    [SerializeField] 
    private TextMeshProUGUI Sender;

    [SerializeField] 
    private Button m_CloseButton;

    [SerializeField]
    private float m_CloseAnimationDuration = 1.0f;
  

    void Start()
    {
        if(m_CloseButton != null)
        {
            m_CloseButton.onClick.AddListener(Close);
        }
    }

    public void Initialize(NotificationConsequence notificationData)
    {
        if (Message != null)
        {
            Message.text = notificationData.NotificationText;
        }

        if (Sender != null)
        {
            Sender.text = notificationData.CharacterName;
        }
    }

    void Close()
    {
        var rectTransform = GetComponent<RectTransform>();
        float width = rectTransform.rect.width;

        StartCoroutine(AnimateAndClose(width, m_CloseAnimationDuration));
    }

    IEnumerator AnimateAndClose(float xDistance, float duration)
    {
        Vector3 startingPosition = transform.position;

        for (float t = 0; t < duration; t += Time.fixedDeltaTime)
        {
            float xOffset = Mathf.Lerp(0.0f, xDistance, t);

            transform.position = startingPosition + new Vector3(xOffset, 0.0f, 0.0f);

            yield return new WaitForFixedUpdate();
        }

        if(OnClosed != null)
        {
            OnClosed.Invoke();
        }

        Destroy(gameObject);
    }
}
