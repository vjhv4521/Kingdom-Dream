public readonly struct EnemyActionContext
{
    public EnemyActionContext(BattleManager battleManager, Combatant enemy, Combatant player)
    {
        BattleManager = battleManager;
        Enemy = enemy;
        Player = player;
    }

    public BattleManager BattleManager { get; }
    public Combatant Enemy { get; }
    public Combatant Player { get; }
}
