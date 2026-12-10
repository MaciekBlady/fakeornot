using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CharacterTemplate", menuName = "Scriptable Objects/CharacterTemplate")]
public class CharacterTemplate : ScriptableObject
{
    public List<AudioClip> Gibberish;
    public List<AudioClip> Yells;
}
