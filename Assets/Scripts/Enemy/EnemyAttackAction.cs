using UnityEngine;

[CreateAssetMenu(fileName = "EnemyAttackAction", menuName = "Enemy/Actions/Attack")]
public class EnemyAttackAction : EnemyAction
{
    public int damage = 9;
    public bool addEnemyStrength = true;

    private void OnEnable()
    {
        intentType = EnemyIntentType.Attack;
    }

    private void OnValidate()
    {
        intentType = EnemyIntentType.Attack;
    }

    public override string GetIntentText(Combatant enemy, Combatant player)
    {
        int totalDamage = GetIntentValue(enemy, player);
        return string.IsNullOrEmpty(intentText) ? $"Attack {totalDamage}" : $"{intentText} {totalDamage}";
    }

    public override int GetIntentValue(Combatant enemy, Combatant player)
    {
        int totalDamage = damage;
        if (addEnemyStrength && enemy != null)
        {
            totalDamage += enemy.strength;
        }

        return totalDamage;
    }

    public override void Execute(EnemyActionContext context)
    {
        if (context.Player == null)
        {
            return;
        }

        context.Enemy?.PlayAttackAnimation();
        context.Player.TakeDamage(GetIntentValue(context.Enemy, context.Player));
    }
}
