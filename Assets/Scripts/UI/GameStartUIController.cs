using UnityEngine;
using UnityEngine.UIElements;

public class GameStartUIController : MonoBehaviour
{
    public UIDocument uiDocument;
    public string rootName = "GameStartRoot";
    public string startButtonName = "Start";
    public string exitButtonName = "Exit";

    private VisualElement root;
    private Button startButton;
    private Button exitButton;

    private void Awake()
    {
        Bind();
    }

    private void OnEnable()
    {
        Bind();
        RegisterCallbacks();
        Open();
    }

    private void OnDisable()
    {
        UnregisterCallbacks();
    }

    private void Bind()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }

        if (uiDocument == null || uiDocument.rootVisualElement == null)
        {
            return;
        }

        root = uiDocument.rootVisualElement.Q<VisualElement>(rootName) ?? uiDocument.rootVisualElement;
        startButton = uiDocument.rootVisualElement.Q<Button>(startButtonName);
        exitButton = uiDocument.rootVisualElement.Q<Button>(exitButtonName);
    }

    private void RegisterCallbacks()
    {
        if (startButton != null)
        {
            startButton.clicked -= StartGame;
            startButton.clicked += StartGame;
        }

        if (exitButton != null)
        {
            exitButton.clicked -= ExitGame;
            exitButton.clicked += ExitGame;
        }
    }

    private void UnregisterCallbacks()
    {
        if (startButton != null)
        {
            startButton.clicked -= StartGame;
        }

        if (exitButton != null)
        {
            exitButton.clicked -= ExitGame;
        }
    }

    private void StartGame()
    {
        Close();

        SceneLoadManager sceneLoadManager = FindFirstObjectByType<SceneLoadManager>();
        if (sceneLoadManager != null)
        {
            sceneLoadManager.StartNewGame();
        }
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Open()
    {
        SetVisible(true);
    }

    public void Close()
    {
        SetVisible(false);
    }

    private void SetVisible(bool visible)
    {
        if (root != null)
        {
            root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
