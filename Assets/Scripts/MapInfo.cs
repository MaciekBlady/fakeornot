using UnityEngine;

[CreateAssetMenu(fileName = "MapInfo", menuName = "Scriptable Objects/MapInfo")]
public class MapInfo : ScriptableObject
{
    [SerializeField]
    public MapData[] Data;
}

[System.Serializable]
public struct MapData
{
    public ConditionalImages[] ConditionalData;
    public Sprite DefaultSprite;
}

[System.Serializable]
public struct ConditionalImages
{
    public Sprite Image;
    public string[] Conditions;
}