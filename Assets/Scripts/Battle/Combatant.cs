using TMPro;
using UnityEngine;

public partial class Combatant : MonoBehaviour
{
    public bool isPlayer;
    public CharacterDataSO characterData;

    public int maxHealth = 50;
    public int currentHealth = 50;
    public int block;
    public int strength;
    public int poison;
    public int vulnerable;
    public int weak;

    [Header("UI")]
    public TMP_Text healthText;
    public TMP_Text blockText;
    public TMP_Text strengthText;

    [Header("Events")]
    public CombatantHealthEventSO healthChangedEvent;
    public CombatantHealthEventSO damagedEvent;
    public CombatantHealthEventSO healedEvent;

    [Header("Intent")]
    public Sprite attackIntentIcon;
    public bool IsDead => currentHealth <= 0;

    private Bounds visualBounds;
    private CombatantVFXController vfxController;

    private void Awake()
    {
        ApplyCharacterData(true);
        ResolveAnimator();
        ResolveVFXController();
        vfxController?.HideAll();
        UpdateUI();
    }

    private void OnValidate()
    {
        ApplyCharacterData(true);
    }

    public void ResetForBattle()
    {
        int previousHealth = currentHealth;
        ApplyCharacterData(!isPlayer);
        block = 0;
        strength = 0;
        poison = 0;
        vulnerable = 0;
        weak = 0;
        UpdateUI();
        RefreshBattleAnimationState();
        RaiseHealthChangedEvent(previousHealth, currentHealth, 0, 0);
    }

    public void AddBlock(int amount)
    {
        int blockAmount = Mathf.Max(0, amount);
        block += blockAmount;
        UpdateUI();
        RefreshBattleAnimationState();
    }

    public void AddStrength(int amount)
    {
        strength += amount;
        UpdateUI();
    }

    public void AddPoison(int amount)
    {
        poison += Mathf.Max(0, amount);
        UpdateUI();
    }

    public void AddVulnerable(int amount)
    {
        vulnerable += Mathf.Max(0, amount);
        UpdateUI();
    }

    public void AddWeak(int amount)
    {
        weak += Mathf.Max(0, amount);
        UpdateUI();
    }

    public void Heal(int amount)
    {
        int healAmount = Mathf.Max(0, amount);
        int previousHealth = currentHealth;
        currentHealth = Mathf.Min(maxHealth, currentHealth + healAmount);
        UpdateUI();
        RefreshBattleAnimationState();
        if (healAmount > 0)
        {
            PlayBuffVFX();
        }
        RaiseHealthChangedEvent(previousHealth, currentHealth, healAmount, 0);
    }

    public void TakeDamage(int amount)
    {
        int incomingDamage = Mathf.Max(0, amount);
        int previousHealth = currentHealth;
        int blockedDamage = Mathf.Min(block, incomingDamage);
        block -= blockedDamage;

        int healthDamage = incomingDamage - blockedDamage;
        currentHealth = Mathf.Max(0, currentHealth - healthDamage);
        UpdateUI();
        if (healthDamage > 0)
        {
            PlayHitAnimation();
        }

        RefreshBattleAnimationState();
        RaiseHealthChangedEvent(previousHealth, currentHealth, incomingDamage, blockedDamage);
    }

    public void TakeDirectDamage(int amount)
    {
        int incomingDamage = Mathf.Max(0, amount);
        int previousHealth = currentHealth;
        currentHealth = Mathf.Max(0, currentHealth - incomingDamage);
        UpdateUI();
        if (incomingDamage > 0)
        {
            PlayHitAnimation();
        }

        RefreshBattleAnimationState();
        RaiseHealthChangedEvent(previousHealth, currentHealth, incomingDamage, 0);
    }

    public void ResolvePoison()
    {
        if (poison <= 0)
        {
            return;
        }

        int poisonDamage = poison;
        TakeDirectDamage(poisonDamage);
        PlayDebuffVFX();
        poison = Mathf.Max(0, poison - 1);
        UpdateUI();
    }

    public void TickTurnDebuffs()
    {
        vulnerable = Mathf.Max(0, vulnerable - 1);
        weak = Mathf.Max(0, weak - 1);
        UpdateUI();
    }

    public void TickPlayerTurnDebuffs()
    {
        TickTurnDebuffs();
    }

    public int GetCardDamage(int baseDamage)
    {
        int damage = Mathf.Max(0, baseDamage) + strength;
        if (weak > 0)
        {
            damage = Mathf.CeilToInt(damage * 0.6f);
        }

        return damage;
    }

    public int GetCardBlock(int baseBlock)
    {
        int blockAmount = Mathf.Max(0, baseBlock);
        if (vulnerable > 0)
        {
            blockAmount = Mathf.CeilToInt(blockAmount * 0.6f);
        }

        return blockAmount;
    }

    public void ClearBlock()
    {
        block = 0;
        UpdateUI();
        RefreshBattleAnimationState();
    }

    public void UpdateUI()
    {
        if (healthText != null)
        {
            healthText.text = $"{currentHealth}/{maxHealth}";
        }

        if (blockText != null)
        {
            blockText.text = block.ToString();
        }

        if (strengthText != null)
        {
            strengthText.text = strength.ToString();
        }
    }

    public int GetBaseDamage(int fallbackDamage)
    {
        if (characterData != null)
        {
            return Mathf.Max(0, characterData.baseDamage);
        }

        return Mathf.Max(0, fallbackDamage);
    }

    private void ApplyCharacterData(bool resetHealth)
    {
        if (characterData == null)
        {
            maxHealth = Mathf.Max(1, maxHealth);
            currentHealth = Mathf.Clamp(resetHealth || currentHealth <= 0 ? maxHealth : currentHealth, 0, maxHealth);
            return;
        }

        maxHealth = Mathf.Max(1, characterData.maxHealth);
        currentHealth = Mathf.Clamp(resetHealth ? characterData.StartingHealth : currentHealth, 0, maxHealth);

        if (characterData.attackIntentIcon != null)
        {
            attackIntentIcon = characterData.attackIntentIcon;
        }
    }

    private void CalculateVisualBounds()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        bool hasBounds = false;
        visualBounds = new Bounds(transform.position, Vector3.one);

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null || renderer.GetComponentInParent<Combatant>() != this)
            {
                continue;
            }

            if (!hasBounds)
            {
                visualBounds = renderer.bounds;
                hasBounds = true;
            }
            else
            {
                visualBounds.Encapsulate(renderer.bounds);
            }
        }

    }

    private void ResolveVFXController()
    {
        if (vfxController == null)
        {
            vfxController = GetComponent<CombatantVFXController>();
        }

        if (vfxController == null)
        {
            vfxController = gameObject.AddComponent<CombatantVFXController>();
        }
    }

    public void PlayBuffVFX()
    {
        ResolveVFXController();
        vfxController?.PlayBuff();
    }

    public void PlayDebuffVFX()
    {
        ResolveVFXController();
        vfxController?.PlayDebuff();
    }

    private void RaiseHealthChangedEvent(int previousHealth, int newHealth, int requestedAmount, int blockedAmount)
    {
        int healthDelta = newHealth - previousHealth;
        if (healthDelta == 0)
        {
            return;
        }

        CombatantHealthEventData eventData = new()
        {
            combatant = this,
            isPlayer = isPlayer,
            previousHealth = previousHealth,
            currentHealth = newHealth,
            maxHealth = maxHealth,
            healthDelta = healthDelta,
            requestedAmount = requestedAmount,
            blockedAmount = blockedAmount,
        };

        healthChangedEvent?.RaiseEvent(eventData, this);

        if (healthDelta < 0)
        {
            damagedEvent?.RaiseEvent(eventData, this);
        }
        else if (healthDelta > 0)
        {
            healedEvent?.RaiseEvent(eventData, this);
        }
    }

}
