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
    public string PostText;
}
