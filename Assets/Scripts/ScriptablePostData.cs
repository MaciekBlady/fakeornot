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
    public Texture2D PostPhoto;
    public string PostText;
    public int LikesPerSecond;
    public int CommentsPerSecond;
    public int SharesPerSecond;
    public TrueOrFalseValue CorrectTrueOrFalse;
    public string OnTrueSelectedEvent;
    public string OnFalseSelectedEvent;
}

public enum TrueOrFalseValue
{
    True,
    False
}