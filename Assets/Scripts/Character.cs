using UnityEngine;
using System.Collections.Generic;
using System;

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

    public Action<bool> OnCharacterFinishedTalking;

    public CharacterInfo CharacterData;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Animator = gameObject.GetComponent<Animator>();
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
        m_Animator.SetBool("WalkOut", GameManager.Instance.IsCharacterWalkOut);

        if (SayCooldown <= 0.0f)
        {
            if (GameManager.Instance.IsCharacterIrritated)
            {
                if (CurrentIrritatedOneLinerIndex >= CharacterData.OnCharacterIgnoredTexts.Length)
                {
                    OnCharacterFinishedTalking.Invoke(true);
                    Destroy(gameObject);
                    return;
                }

                // sanitise line index
                CurrentIrritatedOneLinerIndex = CurrentIrritatedOneLinerIndex % CharacterData.OnCharacterIgnoredTexts.Length;

                // say line
                Say(CharacterData.OnCharacterIgnoredTexts[CurrentIrritatedOneLinerIndex]);

                // increment line index
                CurrentIrritatedOneLinerIndex++;
                
            }
            else if (CurrentStoryLineIndex < CharacterData.Dialogue.Length)
            {
                // say line
                Say(CharacterData.Dialogue[CurrentStoryLineIndex]);

                // increment line index
                CurrentStoryLineIndex++;
            }
            else if (CurrentStoryLineIndex >= CharacterData.Dialogue.Length)
            {
                OnCharacterFinishedTalking.Invoke(true);
                Destroy(gameObject);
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
            SayCooldown = 3.0f;
        }
    }
}
