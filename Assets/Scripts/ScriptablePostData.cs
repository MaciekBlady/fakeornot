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

    [SerializeField]
    public string PostTitle;
    
    [SerializeField]
    public Texture2D PostPhoto;

    [SerializeField]
    public string PostText;

    [SerializeField]
    public float EngagementMultiplier;

    [SerializeField]
    public TrueOrFalseValue CorrectTrueOrFalse;

    [SerializeField]
    public string OnTrueSelectedEvent;

    [SerializeField]
    public string OnFalseSelectedEvent;
}

public enum TrueOrFalseValue
{
    True,
    False
}