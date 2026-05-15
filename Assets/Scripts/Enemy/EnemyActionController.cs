using System.Collections.Generic;
using UnityEngine;

public class EnemyActionController : MonoBehaviour
{
    public List<EnemyAction> actions = new();
    public bool loopActions = true;

    private int currentActionIndex;
    private Combatant enemy;

    private void Awake()
    {
        enemy = GetComponent<Combatant>();
        if (enemy == null)
        {
            enemy = GetComponentInParent<Combatant>();
        }
    }

    public void ResetActions()
    {
        currentActionIndex = 0;
    }

    public EnemyAction GetCurrentAction()
    {
        if (actions == null || actions.Count <= 0)
        {
            return null;
        }

        int index = Mathf.Clamp(currentActionIndex, 0, actions.Count - 1);
        return actions[index];
    }

    public string GetCurrentIntentText(Combatant player)
    {
        EnemyAction action = GetCurrentAction();
        return action != null ? action.GetIntentText(enemy, player) : string.Empty;
    }

    public EnemyIntentType GetCurrentIntentType()
    {
        EnemyAction action = GetCurrentAction();
        return action != null ? action.intentType : EnemyIntentType.None;
    }

    public int GetCurrentIntentValue(Combatant player)
    {
        EnemyAction action = GetCurrentAction();
        return action != null ? action.GetIntentValue(enemy, player) : 0;
    }

    public Sprite GetCurrentIntentIcon()
    {
        EnemyAction action = GetCurrentAction();
        return action != null ? action.intentIcon : null;
    }

    public void ExecuteCurrentAction(BattleManager battleManager, Combatant player)
    {
        EnemyAction action = GetCurrentAction();
        if (action == null)
        {
            return;
        }

        action.Execute(new EnemyActionContext(battleManager, enemy, player));
        AdvanceAction();
    }

    private void AdvanceAction()
    {
        if (actions == null || actions.Count <= 0)
        {
            return;
        }

        currentActionIndex++;
        if (currentActionIndex >= actions.Count)
        {
            currentActionIndex = loopActions ? 0 : actions.Count - 1;
        }
    }
}
