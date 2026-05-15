using UnityEngine;

public abstract class EnemyAction : ScriptableObject
{
    public EnemyIntentType intentType = EnemyIntentType.None;
    public string intentText = "Intent";
    public Sprite intentIcon;

    public virtual string GetIntentText(Combatant enemy, Combatant player)
    {
        return intentText;
    }

    public virtual int GetIntentValue(Combatant enemy, Combatant player)
    {
        return 0;
    }

    public abstract void Execute(EnemyActionContext context);
}
