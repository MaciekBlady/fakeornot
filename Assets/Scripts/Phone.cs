using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class Phone : MonoBehaviour
{
    [SerializeField]
    private Transform m_HiddenPositionAnchor = null;

    [SerializeField]
    private Transform m_ShownPositionAnchor = null;

    [SerializeField]
    private float m_AnimateDuration = 1.0f;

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
                transform.position, 
                m_ShownPositionAnchor.transform.position, 
                m_AnimateDuration));
        }
        else
        {
            StartCoroutine(AnimatePosition(
               transform.position,
                m_HiddenPositionAnchor.transform.position,
                m_AnimateDuration));
        }
    }

    IEnumerator AnimatePosition(Vector3 from, Vector3 to, float duration)
    {
        for (float t = 0; t < duration; t += Time.fixedDeltaTime)
        {
            Vector3 interpolatedPosition = Vector3.Lerp(from, to, (t / duration));
            transform.position = interpolatedPosition;

            yield return new WaitForFixedUpdate();
        }
    }

    private void OnDestroy()
    {
        GameManager.Instance.OnTogglePhoneRequested -= ToggleShown;
    }
}


