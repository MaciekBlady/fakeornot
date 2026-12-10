using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Scriptable Objects/CharacterData")]
public class CharacterData : ScriptableObject
{
    [SerializeField]
    public CharacterInfo[] Data;
}

[System.Serializable]
public struct CharacterInfo
{
    public int VisitorID;
    public bool IsRetriggerable;
    public string[] Conditions;
    public string CharacterName;
    public Sprite CharacterSprite;
    public string[] Dialogue;
    public string[] OnCharacterIgnoredTexts;
    public NotificationConsequence[] OnCharacterIgnoredConsequences;
    public string[] OnEndDialogueEvents;
    public CharacterTemplate VoiceTemplate;
}