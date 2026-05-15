using UnityEngine;

public enum CharacterType
{
    Player,
    Enemy,
    Boss
}

[CreateAssetMenu(fileName = "CharacterDataSO", menuName = "Game Data/Character Data")]
public class CharacterDataSO : ScriptableObject
{
    public string characterName;
    public CharacterType characterType;

    [Header("Battle Stats")]
    [Min(1)]
    public int maxHealth = 50;
    [Min(0)]
    public int startingHealth = 0;
    [Min(0)]
    public int baseDamage = 6;

    [Header("Visuals")]
    public Sprite portrait;
    public Sprite attackIntentIcon;

    public int StartingHealth => startingHealth <= 0 ? maxHealth : Mathf.Min(startingHealth, maxHealth);
}
