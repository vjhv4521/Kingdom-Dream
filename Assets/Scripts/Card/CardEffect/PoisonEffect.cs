using UnityEngine;

[CreateAssetMenu(fileName = "PoisonEffect", menuName = "CardEffect/PoisonEffect")]
public class PoisonEffect : CardEffect
{
    public int defaultPoison = 4;

    public override void Execute(Combatant caster, Combatant target)
    {
        Execute(caster, target, null);
    }

    public override void Execute(Combatant caster, Combatant target, CardDataSO sourceCard)
    {
        Combatant poisonTarget = effectTarget == CardEffectTarget.Self ? caster : target;
        if (poisonTarget == null)
        {
            return;
        }

        int poisonAmount = GetEffectValue(sourceCard, defaultPoison);
        poisonTarget.AddPoison(poisonAmount);
    }
}
