using UnityEngine;
[CreateAssetMenu(fileName = "DamageEffect", menuName = "CardEffect/DamageEffect")]
public class DamageEffect : CardEffect
{
    public override void Execute(Combatant caster, Combatant target)
    {
        Execute(caster, target, null);
    }

    public override void Execute(Combatant caster, Combatant target, CardDataSO sourceCard)
    {
        if(target == null) return;
        int damage = caster != null ? caster.GetCardDamage(GetEffectValue(sourceCard)) : GetEffectValue(sourceCard);
        switch (effectTarget)
        {
            case CardEffectTarget.Target:
                if (target != null)
                {
                    target.TakeDamage(damage);
                }
                break;
            case CardEffectTarget.All:
                foreach (GameObject enemyObject in GameObject.FindGameObjectsWithTag("Enemy"))
                {
                    Combatant enemy = enemyObject.GetComponentInParent<Combatant>();
                    if (enemy != null)
                    {
                        enemy.TakeDamage(damage);
                    }
                }
                break;
        }
    }
}
