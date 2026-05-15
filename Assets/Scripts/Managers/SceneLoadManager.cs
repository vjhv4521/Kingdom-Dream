using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public class SceneLoadManager : MonoBehaviour
{
    private AssetReference currentScene;
    private Scene loadedScene; // 记录当前已加载的场景

    public AssetReference map;

    public MapLayoutSO mapLayout;
    public RoomType battleRoomTypes = RoomType.NormalArmy | RoomType.HardArmy | RoomType.Boss;

    private Vector2Int currentRoomVector;

    private bool hasGenerated = false; // 防止重复生成

    [Header(" 广播")]
    public ObjectEventSO afterRoomLoadedEvent;


    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if(mapLayout!=null)
        {
            mapLayout.mapRoomDataList.Clear();
            mapLayout.linePositions.Clear();
        }

        _ = InitialLoadMap();
    }

    public async void StartNewGame()
    {
        if(mapLayout!=null)
        {
            mapLayout.mapRoomDataList.Clear();
            mapLayout.linePositions.Clear();
        }

        StopBattleSystems();
        await UnloadSceneTask();
        await LoadSceneTask(map);
    }

    private async Awaitable InitialLoadMap()
    {
        await LoadSceneTask(map);
    }

    // 监听房间点击事件
    public async void OnLoadRoomEvent(object data)
    {
        RoomType loadedRoomType = 0;

        if (data is Room)
        {
            Room currentRoom = (Room)data;
            var currentData = currentRoom.roomDate;
            currentRoomVector = new(currentRoom.column,currentRoom.line);    
            currentScene = currentData.roomScene;
            loadedRoomType = currentData.roomType;
        }
        await UnloadSceneTask();
        await LoadSceneTask(currentScene);

        if (IsBattleRoom(loadedRoomType))
        {
            BattleManager battleManager = FindFirstObjectByType<BattleManager>();
            if (battleManager != null)
            {
                battleManager.upgradeRewardCount = GetUpgradeRewardCount(loadedRoomType);
                battleManager.StartBattle();
            }
        }
        else
        {
            StopBattleSystems();
        }

        afterRoomLoadedEvent.RaiseEvent(currentRoomVector, this);
    }

    // 监听返回地图事件
    public async void LoadMap()
    {
       // mapLayout.mapRoomDataList.Clear();
        //mapLayout.linePositions.Clear();
        StopBattleSystems();
        await UnloadSceneTask();
        await LoadSceneTask(map);
    }

    private bool IsBattleRoom(RoomType roomType)
    {
        return (battleRoomTypes & roomType) != 0;
    }

    private int GetUpgradeRewardCount(RoomType roomType)
    {
        return roomType switch
        {
            RoomType.NormalArmy => 1,
            RoomType.HardArmy => 2,
            _ => 0,
        };
    }

    private void StopBattleSystems()
    {
        BattleManager battleManager = FindFirstObjectByType<BattleManager>();
        if (battleManager != null)
        {
            battleManager.StopBattleWithoutMapReturn();
        }
    }

    private async Awaitable LoadSceneTask(AssetReference sceneRef)
    {
        var s = sceneRef.LoadSceneAsync(LoadSceneMode.Additive);
        await s.Task;

        if (s.Status == AsyncOperationStatus.Succeeded)
        {
            loadedScene = s.Result.Scene; // 记录加载的场景
            SceneManager.SetActiveScene(loadedScene);
        }
        else
        {
            Debug.LogError("场景加载失败: " + sceneRef);
        }
    }

    private async Awaitable UnloadSceneTask()
    {
        if (loadedScene.isLoaded)
        {
            await SceneManager.UnloadSceneAsync(loadedScene);
        }
    }
}
