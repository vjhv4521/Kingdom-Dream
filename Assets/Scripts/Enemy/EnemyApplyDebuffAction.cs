using UnityEngine;

[CreateAssetMenu(fileName = "EnemyApplyDebuffAction", menuName = "Enemy/Actions/Apply Debuff")]
public class EnemyApplyDebuffAction : EnemyAction
{
    public int vulnerable = 1;
    public int weak = 1;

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
        return string.IsNullOrEmpty(intentText) ? "Debuff" : intentText;
    }

    public override void Execute(EnemyActionContext context)
    {
        if (context.Player == null)
        {
            return;
        }

        context.Enemy?.PlaySkillAnimation();
        context.Player.AddVulnerable(vulnerable);
        context.Player.AddWeak(weak);
        context.Player.PlayDebuffVFX();
    }
}
