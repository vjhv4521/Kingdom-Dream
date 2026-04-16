using System.Collections.Generic;
using UnityEngine;
//总体而言是将地图数据通过列表保存到这个so文件里面,包括房间数据和连线数据
[CreateAssetMenu(fileName = "MapLayoutSO", menuName = "Map/MapLayoutSO")]
public class MapLayoutSO : ScriptableObject
{
   public List<MapRoomData> mapRoomDataList = new List<MapRoomData>();
   public List<LinePosition> linePositions = new List<LinePosition>();
}
[System.Serializable]
public class MapRoomData
{
 public float posX, posY;
 public int colum,line;

 public RoomDataSO roomData;
 public RoomState roomState;

 public List<Vector2Int> Linkto = new List<Vector2Int>();
}

[System.Serializable]
public class LinePosition
{
    public SerializeVector3 startPos,endPos;
}