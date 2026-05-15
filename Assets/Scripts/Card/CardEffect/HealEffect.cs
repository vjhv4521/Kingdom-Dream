using UnityEngine;

[CreateAssetMenu(fileName = "HealEffect", menuName = "CardEffect/HealEffect")]
public class HealEffect : CardEffect
{
    public override void Execute(Combatant caster, Combatant target)
    {
        Execute(caster, target, null);
    }

    public override void Execute(Combatant caster, Combatant target, CardDataSO sourceCard)
    {
        Combatant healTarget = effectTarget == CardEffectTarget.Target ? target : caster;
        if (healTarget == null)
        {
            return;
        }

        healTarget.Heal(GetEffectValue(sourceCard));
    }
}
