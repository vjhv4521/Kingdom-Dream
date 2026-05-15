public partial class Combatant
{
    public int CurrentAttackIntent { get; private set; }
    public string CurrentIntentText { get; private set; }

    public void SetIntent(string intent)
    {
        CurrentIntentText = intent;
        CurrentAttackIntent = 0;
    }

    public void SetAttackIntent(int damage)
    {
        CurrentIntentText = $"Attack {damage}";
        CurrentAttackIntent = damage;
    }

    public void ClearIntent()
    {
        SetIntent(string.Empty);
    }
}
