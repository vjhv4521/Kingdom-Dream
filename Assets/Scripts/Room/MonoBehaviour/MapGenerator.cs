using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using UnityEngine;
using System;
using NUnit.Framework;

public class MapGenerator : MonoBehaviour
{
    [Header("地图配置表")]
   public MapConfigSO mapConfig;//地图配置脚本
    [Header("房间预制体")]
    public Room roomPrefab;//房间预制体
    [Header("地图布局表")]
    public MapLayoutSO mapLayout;//地图布局脚本
    [Header("线渲染器预制体")]
    public LineRenderer linePrefab;//线渲染器预制体

    private float screenHeight, screenWidth;//定义地图的高度和宽度

    private float columnWidth;//定义每一列的宽度

    [Header("Map Line Visuals")]
    [SerializeField] private float lineWidth = 0.08f;
    [SerializeField] private Color lineStartColor = new Color(1f, 0.82f, 0.28f, 0.95f);
    [SerializeField] private Color lineEndColor = new Color(1f, 0.48f, 0.12f, 0.95f);
    [SerializeField] private int lineSortingOrder = -5;

    private bool hasGenerated = false;

    private Vector3 generatePoint;

    private float border = 2;//定义房间之间的间距

    private List<Room> rooms = new List<Room>();//房间列表

    private List<LineRenderer> lines = new List<LineRenderer>();//线渲染器列表

    public List<RoomDataSO> roomDataList = new List<RoomDataSO>();//房间数据列表

    private Dictionary<RoomType,RoomDataSO>roomDataDict = new Dictionary<RoomType, RoomDataSO>();//房间数据字典

    // private void Start()
    // {
    //     CreateMap();
    // }


private void OnEnable()
{
        if (hasGenerated) return;
        if(mapLayout!=null&&mapLayout.mapRoomDataList!=null&&mapLayout.mapRoomDataList.Count!=0)
        {
            Debug.Log("地图布局表存在房间数据");
            LoadMap();
            hasGenerated = true;
        }
        else{
            Debug.Log("地图布局表不存在房间数据");
            CreateMap();
        }
}
 
    private void Awake()//初始化
    {
        screenHeight = Camera.main.orthographicSize * 2;//定义地图的高度
        screenWidth = screenHeight * Camera.main.aspect; //定义地图的宽度

        columnWidth = screenWidth / (mapConfig.roomBlueprints.Count + 1);//定义每一列的宽度

        foreach (var roomData in roomDataList)//遍历房间数据列表
        {
            roomDataDict.Add(roomData.roomType, roomData);//将房间类型和房间数据添加到字典中
        }
    }

    public void CreateMap()
    {
        if (hasGenerated) return;
        hasGenerated = true;
        Debug.Log("CreateMap 被调用, StackTrace: " + System.Environment.StackTrace);
        List<Room> PreviousColumnRooms = new List<Room>();//上一列的房间列表

        for (int column = 0; column < mapConfig.roomBlueprints.Count; column++)
{
    var Blueprint = mapConfig.roomBlueprints[column];
    var amount = UnityEngine.Random.Range(Blueprint.min, Blueprint.max + 1);
    var roomGapY = screenHeight / (amount + 1); // ✅ 移到这里，每列单独计算

    float posX = -screenWidth / 2 + border + columnWidth * column;
    
    // ✅ 最后一列单独处理X
    if (column == mapConfig.roomBlueprints.Count - 1)
        posX = screenWidth / 2 - border * 2;

    List<Room> CurrentColumnRooms = new List<Room>();

    for (int i = 0; i < amount; i++)
    {
        float posY = screenHeight / 2 - roomGapY * (i + 1); // ✅ 去掉硬编码的 -2
        var newposition = new Vector3(posX, posY, 0);

        var room = Instantiate(roomPrefab, newposition, Quaternion.identity, transform);
        RoomType newType = GetRandomRoomType(Blueprint.roomType);

        room.roomState = (column == 0) ? RoomState.Attainable : RoomState.Locked;
        room.SetupRoom(column, i, GetRoomData(newType));
        rooms.Add(room);
        CurrentColumnRooms.Add(room);
    }

    if (PreviousColumnRooms.Count > 0)
        CreateConnections(PreviousColumnRooms, CurrentColumnRooms);

    PreviousColumnRooms = CurrentColumnRooms;
}
        SaveMap();//保存地图
    }

    private void CreateConnections(List<Room> column1, List<Room> column2)//创建当前列的房间与上一列的房间的连接
    {
        HashSet<Room> connectedColumn2Rooms = new HashSet<Room>();//已连接的上一列的房间列表

        foreach (var room in column1)
        {
            var targetRoom = ConnectToRandomRoom(room, column2,false);//将当前列的房间连接到上一列的房间
            connectedColumn2Rooms.Add(targetRoom);//将上一列的房间添加到已连接的上一列的房间列表
        }

        foreach(var room in column2)
        {
            if(!connectedColumn2Rooms.Contains(room))//如果上一列的房间没有被连接
            {
                ConnectToRandomRoom(room, column1,true);//将上一列的房间连接到当前列的房间
            }
        }
    }
    
    private Room ConnectToRandomRoom(Room room, List<Room> column2,bool check)//将当前列的房间连接到上一列的房间
    {
        Room targetRoom;

        targetRoom = column2[UnityEngine.Random.Range(0, column2.Count)];//随机选择上一列的房间
        if(check)
        {
            targetRoom.Linkto.Add(new (room.column,room.line));//将当前列的房间添加到上一列的房间的连接列表
        }
        else
        {
            room.Linkto.Add(new (targetRoom.column,targetRoom.line));//将上一列的房间添加到当前列的房间的连接列表
        }
        //创建房间连线
        var line = Instantiate(linePrefab, transform);//实例化线渲染器
        line.SetPosition(0, room.transform.position);//设置线渲染器的第一个点
        line.SetPosition(1, targetRoom.transform.position);//设置线渲染器的第二个点
        
        lines.Add(line);//将线渲染器添加到线渲染器列表
        ConfigureLine(line);
        return targetRoom;
    }
    
[ContextMenu("ReGenerateMap")]
public void ReGenerateMap()//重新生成地图 点击按钮来实现
{
    mapLayout.mapRoomDataList.Clear();
    mapLayout.linePositions.Clear();

    foreach (var room in rooms) Destroy(room.gameObject);
    rooms.Clear();
    foreach (var line in lines) Destroy(line.gameObject);
    lines.Clear();

    hasGenerated = false;
    CreateMap();
}


    private RoomDataSO GetRoomData(RoomType roomType)//根据房间类型获取房间数据
    {
        return roomDataDict[roomType];//返回房间数据
    }

    private RoomType GetRandomRoomType(RoomType flags)//随机获取房间类型
    {
       string[] option = flags.ToString().Split(',');//将房间类型转换为字符串数组,本质上是将原本自己所选房间类型通过拆分并保存到数组来生成房间

       string randomOption = option[UnityEngine.Random.Range(0, option.Length)];//得到一个随机的房间类型在所选的房间类型中
      
       RoomType roomType = (RoomType)Enum.Parse(typeof(RoomType), randomOption);//将随机选择的字符串转换为房间类型

        return roomType;//返回获得的房间的类型
    }

    private void SaveMap()
    {
       mapLayout.mapRoomDataList.Clear();//清空地图布局表的房间数据列表
       mapLayout.linePositions.Clear();//清空地图布局表的连线数据列表
       for(int i = 0;i<rooms.Count;i++)
       {
          var room = new MapRoomData();//创建一个新的房间数据
            {
                room.posX = rooms[i].transform.position.x;
                room.posY = rooms[i].transform.position.y;
                room.colum = rooms[i].column;
                room.line = rooms[i].line;
                room.roomData = rooms[i].roomDate;
                room.roomState = rooms[i].roomState;
                room.Linkto = new List<Vector2Int>(rooms[i].Linkto);//将当前房间的连接列表添加到房间数据的连接列表
                mapLayout.mapRoomDataList.Add(room);//将房间数据添加到地图布局表的房间数据列表
            };
       }
            //mapLayout.mapRoomDataList.Add(room);//将房间数据添加到地图布局表的房间数据列表


           // mapLayout.linePositions = new List<LinePosition>();
            //添加所有连线

            for(int j = 0;j<lines.Count;j++)
            {
               var line = new LinePosition();//创建一个新的连线数据
                {
                    line.startPos = new SerializeVector3(lines[j].GetPosition(0));
                    line.endPos = new SerializeVector3(lines[j].GetPosition(1));
                    mapLayout.linePositions.Add(line);//将连线数据添加到地图布局表的连线数据列表
                };

                //mapLayout.linePositions.Add(line);//将连线数据添加到地图布局表的连线数据列表
            }
       
    }

    private void LoadMap()
    {
        for(int i = 0;i<mapLayout.mapRoomDataList.Count;i++)
        {
            var newPos = new Vector3(mapLayout.mapRoomDataList[i].posX,mapLayout.mapRoomDataList[i].posY,0);
            var newRoom = Instantiate(roomPrefab, newPos, Quaternion.identity, transform);//实例化房间
            newRoom.roomState = mapLayout.mapRoomDataList[i].roomState;
            newRoom.SetupRoom(mapLayout.mapRoomDataList[i].colum,mapLayout.mapRoomDataList[i].line,mapLayout.mapRoomDataList[i].roomData);
            newRoom.Linkto = new List<Vector2Int>(mapLayout.mapRoomDataList[i].Linkto);//将当前房间的连接列表添加到房间的连接列表
            rooms.Add(newRoom);
        }

        //加载所有连线
        for(int j = 0;j<mapLayout.linePositions.Count;j++)
        {
            var line = Instantiate(linePrefab, transform);//实例化线渲染器
            line.SetPosition(0, mapLayout.linePositions[j].startPos.ToVector3());//设置线渲染器的第一个点
            line.SetPosition(1, mapLayout.linePositions[j].endPos.ToVector3());//设置线渲染器的第二个点
            lines.Add(line);//将线渲染器添加到线渲染器列表
        }

        foreach (LineRenderer line in lines)
        {
            ConfigureLine(line);
        }
    }

    private void ConfigureLine(LineRenderer line)
    {
        if (line == null)
        {
            return;
        }

        line.startWidth = lineWidth;
        line.endWidth = lineWidth;
        line.startColor = lineStartColor;
        line.endColor = lineEndColor;
        line.numCapVertices = 6;
        line.numCornerVertices = 6;
        line.sortingOrder = lineSortingOrder;
    }
}
