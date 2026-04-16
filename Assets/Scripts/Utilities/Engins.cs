using System;

[Flags]//实现多选

public enum RoomType//通过设置给每个变量赋值来实现多选
{
    NormalArmy = 1,//普通小兵房间

    Shop= 4,//商店房间

    Treasure= 8,//宝藏房间

    HardArmy= 2,//精英小怪房间

    RestRoom= 16,//休息房间
    Boss= 32//最终boss房间
}

public enum RoomState
{
    Locked,//房间被锁了，不能进入

    Visited,//房间解锁可以进入

    Attainable,//房间可以到达
    
}