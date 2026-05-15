using System;

[Flags]
public enum RoomType
{
    NormalArmy = 1,
    Shop = 4,
    Treasure = 8,
    HardArmy = 2,
    RestRoom = 16,
    Boss = 32
}

public enum RoomState
{
    Locked,
    Visited,
    Attainable,
}

public enum CardType
{
    Attack,
    Defense,
    Skill,
    Abilities
}

public enum CardEffectType
{
    Damage,
    Block,
    Heal,
    Strength,
    Poison,
    Draw
}

public enum BattleState
{
    None,
    PlayerTurn,
    EnemyTurn,
    Won,
    Lost
}

public enum CardEffectTarget
{
    Self,
    Target,
    All
}
