using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class RestRoomUIController : MonoBehaviour
{
    public UIDocument uiDocument;
    public string activeSceneName = "Rest Room";
    public string rootName = "RestRoomPanel";
    public string restButtonName = "RestButton";
    public string returnMapButtonName = "ReturnMapButton";
    public float healPercent = 0.25f;

    private VisualElement root;
    private Button restButton;
    private Button returnMapButton;
    private bool hasRested;
    private string lastSceneName;

    private void Awake()
    {
        ResolveReferences();
        CacheElements();
        SetVisible(false);
    }

    private void OnEnable()
    {
        ResolveReferences();
        CacheElements();
        RegisterCallbacks();
        RefreshForActiveScene();
    }

    private void OnDisable()
    {
        UnregisterCallbacks();
    }

    private void Update()
    {
        RefreshForActiveScene();
    }

    private void ResolveReferences()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }
    }

    private void CacheElements()
    {
        if (uiDocument == null || uiDocument.rootVisualElement == null)
        {
            return;
        }

        root = uiDocument.rootVisualElement.Q<VisualElement>(rootName) ?? uiDocument.rootVisualElement;
        restButton = uiDocument.rootVisualElement.Q<Button>(restButtonName);
        returnMapButton = uiDocument.rootVisualElement.Q<Button>(returnMapButtonName);
    }

    private void RegisterCallbacks()
    {
        UnregisterCallbacks();

        if (restButton != null)
        {
            restButton.clicked += Rest;
        }

        if (returnMapButton != null)
        {
            returnMapButton.clicked += ReturnToMap;
        }
    }

    private void UnregisterCallbacks()
    {
        if (restButton != null)
        {
            restButton.clicked -= Rest;
        }

        if (returnMapButton != null)
        {
            returnMapButton.clicked -= ReturnToMap;
        }
    }

    private void RefreshForActiveScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        bool active = sceneName == activeSceneName;

        if (active && lastSceneName != sceneName)
        {
            hasRested = false;
            DisableLegacyBackButtons();
        }

        lastSceneName = sceneName;
        SetVisible(active);
        RefreshButtons();
    }

    private void Rest()
    {
        PlayerRunState runState = ResolvePlayerRunState();
        runState.HealByMaxHealthPercent(healPercent);
        hasRested = true;
        RefreshButtons();
    }

    private PlayerRunState ResolvePlayerRunState()
    {
        PlayerRunState runState = FindFirstObjectByType<PlayerRunState>();
        if (runState != null)
        {
            return runState;
        }

        GameObject stateObject = new("Player Run State");
        return stateObject.AddComponent<PlayerRunState>();
    }

    private void RefreshButtons()
    {
        if (restButton != null)
        {
            restButton.style.display = hasRested ? DisplayStyle.None : DisplayStyle.Flex;
        }
    }

    private void SetVisible(bool visible)
    {
        if (uiDocument != null && uiDocument.rootVisualElement != null)
        {
            uiDocument.rootVisualElement.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    private void ReturnToMap()
    {
        SetVisible(false);
        SceneLoadManager sceneLoadManager = FindFirstObjectByType<SceneLoadManager>();
        sceneLoadManager?.LoadMap();
    }

    private void DisableLegacyBackButtons()
    {
        FinishRoom[] finishRooms = FindObjectsByType<FinishRoom>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (FinishRoom finishRoom in finishRooms)
        {
            if (finishRoom != null && finishRoom.gameObject.scene == SceneManager.GetActiveScene())
            {
                finishRoom.gameObject.SetActive(false);
            }
        }
    }
}
