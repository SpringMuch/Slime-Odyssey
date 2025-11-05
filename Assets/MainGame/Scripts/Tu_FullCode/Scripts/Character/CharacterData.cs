using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Character data",menuName ="Data/Character Data")]
public class CharacterData : ScriptableObject
{
    public string nameCharacter;
    public float maxHP;
    public float damgeBase;
    public float speed;
}
