using System;

[Serializable]
public class CombatantHealthEventData
{
    public Combatant combatant;
    public bool isPlayer;
    public int previousHealth;
    public int currentHealth;
    public int maxHealth;
    public int healthDelta;
    public int requestedAmount;
    public int blockedAmount;

    public bool IsDamage => healthDelta < 0;
    public bool IsHeal => healthDelta > 0;
}
