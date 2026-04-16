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

    private async Awaitable InitialLoadMap()
    {
        await LoadSceneTask(map);
    }

    // 监听房间点击事件
    public async void OnLoadRoomEvent(object data)
    {
        if (data is Room)
        {
            Room currentRoom = (Room)data;
            var currentData = currentRoom.roomDate;
            currentRoomVector = new(currentRoom.column,currentRoom.line);    
            currentScene = currentData.roomScene;
        }
        await UnloadSceneTask();
        await LoadSceneTask(currentScene);

        afterRoomLoadedEvent.RaiseEvent(currentRoomVector, this);
    }

    // 监听返回地图事件
    public async void LoadMap()
    {
       // mapLayout.mapRoomDataList.Clear();
        //mapLayout.linePositions.Clear();
        await UnloadSceneTask();
        await LoadSceneTask(map);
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