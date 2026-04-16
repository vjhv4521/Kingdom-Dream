using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu( fileName = "MapConfig", menuName = "Map/MapConfigSO")]
public class MapConfigSO : ScriptableObject
{
   public List<RoomBlueprint> roomBlueprints;//房间蓝图列表
  
}
[System.Serializable]
public class RoomBlueprint
{
    public int min,max;//会出现的最少房间和最多房间数

    public RoomType roomType;
}