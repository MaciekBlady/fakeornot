using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections;

public class Character : MonoBehaviour
{
    private Animator m_Animator = null;
    [SerializeField] private GameObject DialogueSpawner = null;
    [SerializeField] private GameObject DialogueBoxPrefab = null;
    [SerializeField] List<string> IrritatedOneLiners = new List<string>();
    [SerializeField] List<string> StoryLines = new List<string>();
    [SerializeField] private GameObject SpriteObject = null;
    private float SayCooldown = 0.0f;
    private int CurrentIrritatedOneLinerIndex = 0;
    private int CurrentStoryLineIndex = 0;

    public Action<CharacterInfo, bool> OnCharacterFinishedTalking;

    public CharacterInfo CharacterData;
    public CharacterTemplate Template;

    private AudioSource m_AudioSource;

    private bool m_IsCharacterWalkOut = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Animator = gameObject.GetComponent<Animator>();
        m_AudioSource = gameObject.GetComponent<AudioSource>();
    }

    public void ApplyCharacterData(CharacterInfo Data)
    {
        CharacterData = Data;
        SpriteObject.GetComponent<SpriteRenderer>().sprite = CharacterData.CharacterSprite;
    }
    
    // Update is called once per frame
    void Update()
    {
        m_Animator.SetBool("Irritated", GameManager.Instance.IsCharacterIrritated);
        m_Animator.SetBool("Talking", GameManager.Instance.IsCharacterTalking);
        m_Animator.SetBool("WalkOut", m_IsCharacterWalkOut);

        if (SayCooldown <= 0.0f)
        {
            if (GameManager.Instance.IsCharacterIrritated)
            {
                if (CurrentIrritatedOneLinerIndex >= CharacterData.OnCharacterIgnoredTexts.Length)
                {
                    TriggerCharacterWalkout();
                    return;
                }

                // sanitise line index
                CurrentIrritatedOneLinerIndex = CurrentIrritatedOneLinerIndex % CharacterData.OnCharacterIgnoredTexts.Length;

                // say line
                Say(CharacterData.OnCharacterIgnoredTexts[CurrentIrritatedOneLinerIndex], true);

                // increment line index
                CurrentIrritatedOneLinerIndex++;
                
            }
            else if (CurrentStoryLineIndex < CharacterData.Dialogue.Length)
            {
                // say line
                Say(CharacterData.Dialogue[CurrentStoryLineIndex], false);

                // increment line index
                CurrentStoryLineIndex++;
            }
            else if (CurrentStoryLineIndex >= CharacterData.Dialogue.Length)
            {
                TriggerCharacterWalkout();
                //OnCharacterFinishedTalking.Invoke(CharacterData, false);
            }
        }
        
        if (SayCooldown > 0.0f)
        {
            SayCooldown -= Time.deltaTime;
        }
    }

    void Say(string text, bool isIrritated)
    {
        if (DialogueBoxPrefab != null)
        {
            GameObject DialogueBox = Instantiate(DialogueBoxPrefab, DialogueSpawner.transform.position, Quaternion.identity);
            DialogueBox.GetComponentInChildren<DialogueBox>()?.SetText(text);
            SayCooldown = 3.0f;

            if (isIrritated && CharacterData.VoiceTemplate.Yells.Count > 0)
            {
                m_AudioSource.PlayOneShot(CharacterData.VoiceTemplate.Yells[UnityEngine.Random.Range(0, CharacterData.VoiceTemplate.Yells.Count)]);
            }
            else if (!isIrritated && CharacterData.VoiceTemplate.Gibberish.Count > 0)
            {
                m_AudioSource.PlayOneShot(CharacterData.VoiceTemplate.Gibberish[UnityEngine.Random.Range(0, CharacterData.VoiceTemplate.Gibberish.Count)]);
            }
        }
    }

    private void TriggerCharacterWalkout()
    {
        if (m_IsCharacterWalkOut)
        {
            return;
        }

        m_IsCharacterWalkOut = true;
        StartCoroutine(DelayedDestroy());
    }

    IEnumerator DelayedDestroy()
    {
        yield return new WaitForSeconds(2.0f);

        OnCharacterFinishedTalking.Invoke(CharacterData, false);
        Destroy(gameObject);
    }
}
