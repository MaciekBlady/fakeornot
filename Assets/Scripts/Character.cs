using UnityEngine;
using System.Collections.Generic;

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

    public CharacterInfo CharacterData;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Animator = gameObject.GetComponent<Animator>();
    }

    public void ApplyCharacterData(CharacterInfo Data)
    {
        CharacterData = Data;
        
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
                Say(IrritatedOneLiners[CurrentIrritatedOneLinerIndex]);

                // increment line index
                CurrentIrritatedOneLinerIndex = (CurrentIrritatedOneLinerIndex + 1) % IrritatedOneLiners.Count;
            }
            else if (CurrentStoryLineIndex < CharacterData.Dialogue.Length)
            {
                // say line
                Say(CharacterData.Dialogue[CurrentStoryLineIndex]);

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
            SayCooldown = 3.0f;
        }
    }
}
