using UnityEngine;
using System.Collections.Generic;

public enum TreasureBuffType
{
    FirstTurnEnergyPlusThree,
    FromThirdTurnEnergyPlusOne,
    CardsPerTurnPlusOne,
    PlayerTurnStartBlockSeven,
    FirstTurnEnergyMinusOneThenPlusOne,
    FirstTurnEnemyWeakThree,
}

public class PlayerRunState : MonoBehaviour
{
    public int maxHealth = 50;
    public int currentHealth = 50;
    public List<TreasureBuffType> treasureBuffs = new();

    private bool hasHealthState;
    public bool HasHealthState => hasHealthState;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void ApplyTo(Combatant player)
    {
        if (player == null)
        {
            return;
        }

        if (!hasHealthState)
        {
            SaveFrom(player);
            return;
        }

        player.maxHealth = Mathf.Max(1, maxHealth);
        player.currentHealth = Mathf.Clamp(currentHealth, 0, player.maxHealth);
        player.UpdateUI();
    }

    public void SaveFrom(Combatant player)
    {
        if (player == null)
        {
            return;
        }

        maxHealth = Mathf.Max(1, player.maxHealth);
        currentHealth = Mathf.Clamp(player.currentHealth, 0, maxHealth);
        hasHealthState = true;
    }

    public void HealByMaxHealthPercent(float percent)
    {
        int effectiveMaxHealth = Mathf.Max(1, maxHealth);
        int healAmount = Mathf.CeilToInt(effectiveMaxHealth * Mathf.Max(0f, percent));

        if (!hasHealthState)
        {
            currentHealth = effectiveMaxHealth;
            hasHealthState = true;
            return;
        }

        currentHealth = Mathf.Clamp(currentHealth + healAmount, 0, effectiveMaxHealth);
    }

    public void ResetHealth(Combatant player)
    {
        hasHealthState = false;
        SaveFrom(player);
    }

    public bool HasBuff(TreasureBuffType buffType)
    {
        return treasureBuffs.Contains(buffType);
    }

    public bool AddBuff(TreasureBuffType buffType)
    {
        if (treasureBuffs.Contains(buffType))
        {
            return false;
        }

        treasureBuffs.Add(buffType);
        return true;
    }
}
