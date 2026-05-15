using UnityEngine;

[CreateAssetMenu(fileName = "EnemyApplyPoisonAction", menuName = "Enemy/Actions/Apply Poison")]
public class EnemyApplyPoisonAction : EnemyAction
{
    public int poison = 3;

    private void OnEnable()
    {
        intentType = EnemyIntentType.Debuff;
    }

    private void OnValidate()
    {
        intentType = EnemyIntentType.Debuff;
    }

    public override string GetIntentText(Combatant enemy, Combatant player)
    {
        return string.IsNullOrEmpty(intentText) ? $"Poison {poison}" : $"{intentText} {poison}";
    }

    public override void Execute(EnemyActionContext context)
    {
        if (context.Player == null)
        {
            return;
        }

        context.Enemy?.PlaySkillAnimation();
        context.Player.AddPoison(poison);
        context.Player.PlayDebuffVFX();
    }
}
