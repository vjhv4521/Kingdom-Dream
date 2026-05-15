using UnityEngine;

[CreateAssetMenu(fileName = "StrengthEffect", menuName = "CardEffect/StrengthEffect")]
public class StrengthEffect : CardEffect
{
    public int defaultStrength = 3;

    public override void Execute(Combatant caster, Combatant target)
    {
        Execute(caster, target, null);
    }

    public override void Execute(Combatant caster, Combatant target, CardDataSO sourceCard)
    {
        if (caster == null)
        {
            return;
        }

        int strengthAmount = GetEffectValue(sourceCard, defaultStrength);
        caster.AddStrength(strengthAmount);
    }
}
