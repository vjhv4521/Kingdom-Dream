using UnityEngine;

public abstract class CardEffect : ScriptableObject
{
    public int value;

    public CardEffectTarget effectTarget;

    public abstract void Execute(Combatant caster, Combatant target);

    public virtual void Execute(Combatant caster, Combatant target, CardDataSO sourceCard)
    {
        Execute(caster, target);
    }

    protected int GetEffectValue(CardDataSO sourceCard, int defaultValue = 0)
    {
        if (sourceCard != null && sourceCard.EffectValue > 0)
        {
            return sourceCard.EffectValue;
        }

        if (value > 0)
        {
            return value;
        }

        return defaultValue;
    }
}
