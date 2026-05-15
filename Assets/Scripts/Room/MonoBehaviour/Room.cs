using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Room : MonoBehaviour
{
    public int column;
    public int line;

    private SpriteRenderer spriteRenderer;

    public RoomDataSO roomDate;
    public RoomState roomState;
    public List<Vector2Int> Linkto = new List<Vector2Int>();

    [Header("Room State Colors")]
    public Color attainableColor = Color.white;
    public Color lockedColor = Color.black;
    public Color visitedColor = new Color(1f, 0.9f, 0.1f, 1f);

    [Header("Events")]
    public ObjectEventSO loadRoomEvent;
    public ObjectEventSO afterRoomLoadedEvent;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        ApplyRoomColor();
    }

    private void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            OnRoomClicked();
        }
    }

    private void OnRoomClicked()
    {
        if (roomState == RoomState.Attainable)
        {
            Debug.Log("Enter room: " + roomDate.roomType);
            SetRoomState(RoomState.Visited);
            afterRoomLoadedEvent.RaiseEvent(this, this);
            loadRoomEvent.RaiseEvent(this, this);
        }
        else if (roomState == RoomState.Locked)
        {
            Debug.Log("Room is locked.");
        }
    }

    private void LockSameColumnRooms()
    {
        var allRooms = FindObjectsByType<Room>(FindObjectsSortMode.None);
        foreach (var room in allRooms)
        {
            if (room.column == column && room != this && room.roomState == RoomState.Attainable)
            {
                room.SetRoomState(RoomState.Locked);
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
                    room.SetRoomState(RoomState.Attainable);
                }
            }
        }
    }

    public void SetupRoom(int column, int line, RoomDataSO roomDate)
    {
        this.column = column;
        this.line = line;
        this.roomDate = roomDate;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer != null && roomDate != null)
        {
            spriteRenderer.sprite = roomDate.roomIcon;
        }

        ApplyRoomColor();
    }

    public void SetRoomState(RoomState newState)
    {
        roomState = newState;
        ApplyRoomColor();
    }

    public void ApplyRoomColor()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            return;
        }

        spriteRenderer.color = roomState switch
        {
            RoomState.Attainable => attainableColor,
            RoomState.Locked => lockedColor,
            RoomState.Visited => visitedColor,
            _ => Color.white,
        };
    }
}
