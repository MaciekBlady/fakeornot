using UnityEngine;

public class Character : MonoBehaviour
{
    private Animator m_Animator = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Animator = gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        m_Animator.SetBool("Irritated", GameManager.Instance.IsCharacterIrritated);
        m_Animator.SetBool("Talking", GameManager.Instance.IsCharacterTalking);
        m_Animator.SetBool("WalkOut", GameManager.Instance.IsCharacterWalkOut);
    }
}
