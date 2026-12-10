using System;
using System.Collections;
using UnityEngine;

public class Phone : MonoBehaviour
{
    [SerializeField]
    private Transform m_HiddenPositionAnchor = null;

    [SerializeField]
    private Transform m_ShownPositionAnchor = null;

    [SerializeField]
    private float m_AnimateDuration = 1.0f;

    [SerializeField]
    private float m_HiddenUniformScale = 0.8f;

    [SerializeField]
    private float m_ShownUniformScale = 1.2f;

    bool m_Shown = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.OnTogglePhoneRequested += ToggleShown;
        transform.position = m_ShownPositionAnchor.position;
        ToggleShown(true);
    }

    void ToggleShown(bool show)
    {
        m_Shown = show;

        if(show)
        {
            StartCoroutine(AnimatePosition(
                m_ShownPositionAnchor, 
                m_ShownUniformScale,
                m_AnimateDuration,
                show));
        }
        else
        {
            StartCoroutine(AnimatePosition(
                m_HiddenPositionAnchor,
                m_HiddenUniformScale,
                m_AnimateDuration,
                show));
        }
    }

    IEnumerator AnimatePosition(Transform targetTransfrorm, float targetScale, float duration, bool shown)
    {
        Vector3 currentScale = transform.localScale;
        Vector3 currentPosition = transform.position;
        Quaternion currentRotation = transform.rotation;

        for (float t = 0; t < duration; t += Time.fixedDeltaTime)
        {
            transform.position = Vector3.Lerp(currentPosition, targetTransfrorm.position, (t / duration)); 
            transform.localScale = Vector3.Lerp(currentScale, Vector3.one * targetScale, (t / duration));
            transform.rotation = Quaternion.Slerp(currentRotation, targetTransfrorm.rotation, (t / duration));

            yield return new WaitForFixedUpdate();
        }

        GameManager.Instance.IsCharacterIrritated = shown;
    }

    private void OnDestroy()
    {
        if(GameManager.Instance != null)
        {
            GameManager.Instance.OnTogglePhoneRequested -= ToggleShown;
        }
    }
}


