using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine.InputSystem;
using UnityEngine;

public class Room : MonoBehaviour//房间类
{

    public int column;//列

    public int line;//横向用来表示坐标

    private SpriteRenderer spriteRenderer;//房间图标渲染器

    public RoomDataSO roomDate;//房间数据脚本ableObject

    public RoomState roomState;//房间状态

    public List<Vector2Int> Linkto = new List<Vector2Int>();//房间连接的房间坐标列表

    [Header("广播")]
    public ObjectEventSO loadRoomEvent;//房间点击事件
    public ObjectEventSO afterRoomLoadedEvent;//房间加载完成后事件

    private void Awake()//初始化
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();//获取房间图标渲染器
    }

    // private void Start()
    // {
    // SetupRoom(0,0,roomDate);//设置房间
    // }
    // private void OnMouseDown()//点击房间
    // {
    //     UnityEngine.Debug.Log("点击了！roomState = " + roomState);
    //     if(roomState == RoomState.Attainable)//如果房间状态是可到达
    //     {
    //         roomState = RoomState.Visited;
    //         UnlockNextRooms();//解锁下一个房间
    //         loadRoomEvent.RaiseEvent(roomDate,this);//加载房间

    //     }
        
    // }
     private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                OnRoomClicked();
            }
        }
    }

    private void OnRoomClicked()
    {
        if (roomState == RoomState.Attainable)
        {
            UnityEngine.Debug.Log("进入房间: " + roomDate.roomType);
            roomState = RoomState.Visited;
            //LockSameColumnRooms();//锁定同一列的房间
            //UnlockNextRooms();
            afterRoomLoadedEvent.RaiseEvent(this, this);
            loadRoomEvent.RaiseEvent(this, this);
        }
        else if (roomState == RoomState.Locked)
        {
            UnityEngine.Debug.Log("房间被锁了");
        }
    }

    private void LockSameColumnRooms()//锁定同一列的房间
    {
        var allRooms = FindObjectsByType<Room>(FindObjectsSortMode.None);
        foreach (var room in allRooms)
        {
            if (room.column == this.column && room != this&&room.roomState == RoomState.Attainable)
            {
                room.roomState = RoomState.Locked;
            }
        }
    }
    private void UnlockNextRooms()
    {
        var allRooms = FindObjectsByType<Room>(FindObjectsSortMode.None);
        foreach (var linkedCoord in Linkto)
        {
            foreach (var room in allRooms)
            {
                if (room.column == linkedCoord.x && room.line == linkedCoord.y)
                {
                    room.roomState = RoomState.Attainable;
                }
            }
        }
    }
    /// <summary>
    /// 在创建房间时调用，用来设置房间的属性
    /// </summary>
    /// <param name="column">列</param>
    /// <param name="line">横向用来表示坐标</param>
    /// <param name="roomDate">房间数据脚本ableObject</param>
    public void SetupRoom(int column,int line,RoomDataSO roomDate)//设置房间
    {
        this.column = column;//设置列
        this.line = line;//设置行
        this.roomDate = roomDate;//设置房间数据
        
        spriteRenderer.sprite = roomDate.roomIcon;//设置房间图标

        spriteRenderer.color =  roomState switch
        {
            RoomState.Attainable => Color.white,
            RoomState.Locked => Color.gray,
            RoomState.Visited => Color.green,
            _ => throw new System.NotImplementedException(),
        };//设置房间图标颜色
        }     
 }

