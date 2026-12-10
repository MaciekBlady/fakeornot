using UnityEngine;

[CreateAssetMenu(fileName = "ScriptablePostData", menuName = "Scriptable Objects/ScriptablePostData")]
public class ScriptablePostData : ScriptableObject
{
    [SerializeField]
    public PostInfo[] Data;


}

[System.Serializable]
public struct PostInfo
{
    public bool IsRetriggerable;
    public string[] Conditions;
    public string PostTitle;
    public Sprite PostPhoto;
    public string PostText;
    public int LikesPerSecond;
    public int CommentsPerSecond;
    public int SharesPerSecond;
    public TrueOrFalseValue CorrectTrueOrFalse;
    public PostSelectEvent OnTrueSelectedEvent;
    public PostSelectEvent OnFalseSelectedEvent;
    public string[] OnPostAppearedEvents;
}

public enum TrueOrFalseValue
{
    True,
    False
}

[System.Serializable]
public struct PostSelectEvent
{
    public string EventToAdd;
    public NotificationConsequence[] Consequences;
}

[System.Serializable]
public struct NotificationConsequence
{
    public string CharacterName;
    public string NotificationText;
    public float SecondsToWait;
    public float CurrentTime;
}