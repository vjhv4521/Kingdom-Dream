using UnityEngine;

[CreateAssetMenu(fileName = "DefendEffect", menuName = "CardEffect/DefendEffect")]
public class DefendEffect : CardEffect
{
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

        caster.AddBlock(caster.GetCardBlock(GetEffectValue(sourceCard)));
    }
}
