using UnityEngine;

[CreateAssetMenu(fileName = "EnemyGainStrengthAction", menuName = "Enemy/Actions/Gain Strength")]
public class EnemyGainStrengthAction : EnemyAction
{
    public int strength = 3;

    private void OnEnable()
    {
        intentType = EnemyIntentType.Buff;
    }

    private void OnValidate()
    {
        intentType = EnemyIntentType.Buff;
    }

    public override string GetIntentText(Combatant enemy, Combatant player)
    {
        return string.IsNullOrEmpty(intentText) ? $"Strength {strength}" : $"{intentText} {strength}";
    }

    public override void Execute(EnemyActionContext context)
    {
        if (context.Enemy == null)
        {
            return;
        }

        context.Enemy.PlaySkillAnimation();
        context.Enemy.AddStrength(strength);
        context.Enemy.PlayBuffVFX();
    }
}
