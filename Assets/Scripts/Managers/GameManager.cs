using System.Collections.Generic;
using UnityEngine;

public class Gamemanager : MonoBehaviour
{
    public MapLayoutSO mapLayout;

    // 收到 AfterRoomLoadedEvent 事件，data 是被点击的 Room
    public void OnRoomEntered(object data)
    {
        if (data is Room clickedRoom)
        {
            LockSameColumnRooms(clickedRoom);
            UnlockNextRooms(clickedRoom);
            UpdateMapLayoutData(clickedRoom);
        }
    }

    // 锁定同列其他房间
    private void LockSameColumnRooms(Room clickedRoom)
    {
        var allRooms = FindObjectsByType<Room>(FindObjectsSortMode.None);
        foreach (var room in allRooms)
        {
            if (room.column == clickedRoom.column && room != clickedRoom && room.roomState == RoomState.Attainable)
            {
                room.SetRoomState(RoomState.Locked);
                UpdateRoomInLayout(room); // 同步到 SO
            }
        }
    }

    // 解锁下一列相连的房间
    private void UnlockNextRooms(Room clickedRoom)
    {
        var allRooms = FindObjectsByType<Room>(FindObjectsSortMode.None);
        foreach (var linkedCoord in clickedRoom.Linkto)
        {
            foreach (var room in allRooms)
            {
                if (room.column == linkedCoord.x && room.line == linkedCoord.y)
                {
                    room.SetRoomState(RoomState.Attainable);
                    UpdateRoomInLayout(room); // 同步到 SO
                }
            }
        }
    }

    // 更新被点击房间的状态到 SO
    private void UpdateMapLayoutData(Room clickedRoom)
    {
        UpdateRoomInLayout(clickedRoom);
    }

    // 通用：把某个房间的状态同步到 mapLayout SO
    private void UpdateRoomInLayout(Room room)
    {
        for (int i = 0; i < mapLayout.mapRoomDataList.Count; i++)
        {
            if (mapLayout.mapRoomDataList[i].colum == room.column && mapLayout.mapRoomDataList[i].line == room.line)
            {
                mapLayout.mapRoomDataList[i].roomState = room.roomState;
                break;
            }
        }
    }
}
