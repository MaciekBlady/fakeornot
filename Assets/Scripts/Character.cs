using UnityEngine;
using System.Collections.Generic;

public class Character : MonoBehaviour
{
    private Animator m_Animator = null;
    [SerializeField] private GameObject DialogueSpawner = null;
    [SerializeField] private GameObject DialogueBoxPrefab = null;
    [SerializeField] List<string> IrritatedOneLiners = new List<string>();
    [SerializeField] List<string> StoryLines = new List<string>();
    private float SayCooldown = 0.0f;
    private int CurrentIrritatedOneLinerIndex = 0;
    private int CurrentStoryLineIndex = 0;

    private AudioSource m_AudioTalking;
    [SerializeField] private AudioClip TalkingSound;
    private float m_TalkingSoundPitchBase = 1.0f;
    private float m_TalkingSoundPitchSpread = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Animator = gameObject.GetComponent<Animator>();
        m_AudioTalking = gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        m_Animator.SetBool("Irritated", GameManager.Instance.IsCharacterIrritated);
        m_Animator.SetBool("Talking", GameManager.Instance.IsCharacterTalking);
        m_Animator.SetBool("WalkOut", GameManager.Instance.IsCharacterWalkOut);

        if (SayCooldown <= 0.0f)
        {
            if (GameManager.Instance.IsCharacterIrritated)
            {
                // sanitise line index
                CurrentIrritatedOneLinerIndex = CurrentIrritatedOneLinerIndex % IrritatedOneLiners.Count;

                // say line
                m_TalkingSoundPitchBase = 1.2f;
                Say(IrritatedOneLiners[CurrentIrritatedOneLinerIndex]);

                // increment line index
                CurrentIrritatedOneLinerIndex = (CurrentIrritatedOneLinerIndex + 1) % IrritatedOneLiners.Count;
            }
            else if (CurrentStoryLineIndex < StoryLines.Count)
            {
                // say line
                m_TalkingSoundPitchBase = 1.0f;
                Say(StoryLines[CurrentStoryLineIndex]);

                // increment line index
                CurrentStoryLineIndex++;
            }
        }
        
        if (SayCooldown > 0.0f)
        {
            SayCooldown -= Time.deltaTime;
        }
    }

    void Say(string text)
    {
        if (DialogueBoxPrefab != null)
        {
            GameObject DialogueBox = Instantiate(DialogueBoxPrefab, DialogueSpawner.transform.position, Quaternion.identity);
            DialogueBox.GetComponentInChildren<DialogueBox>()?.SetText(text);
            m_AudioTalking.PlayOneShot(TalkingSound, Random.Range(1.0f - m_TalkingSoundPitchSpread, 1.0f + m_TalkingSoundPitchSpread));
            SayCooldown = 3.0f;
        }
    }
}
