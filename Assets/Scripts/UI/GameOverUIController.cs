using UnityEngine;
using UnityEngine.UIElements;

public class GameOverUIController : MonoBehaviour
{
    public UIDocument uiDocument;
    public string titleText = "\u8fd9\u7ec8\u7a76\u662f\u4e00\u573a\u68a6\u800c\u5df2";
    public string returnButtonText = "\u56de\u5230\u5f00\u59cb";

    private VisualElement root;
    private Button returnButton;

    private void OnDisable()
    {
        UnregisterCallbacks();
    }

    public void Open()
    {
        EnsureDocument();
        BuildUI();
        RegisterCallbacks();
        SetVisible(true);
    }

    private void EnsureDocument()
    {
        if (uiDocument != null && uiDocument.rootVisualElement != null)
        {
            return;
        }

        GameStartUIController startUI = FindFirstObjectByType<GameStartUIController>(FindObjectsInactive.Include);
        if (startUI != null && startUI.uiDocument != null)
        {
            uiDocument = startUI.uiDocument;
            return;
        }

        UIDocument[] documents = FindObjectsByType<UIDocument>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (UIDocument document in documents)
        {
            if (document != null && document.rootVisualElement != null)
            {
                uiDocument = document;
                return;
            }
        }
    }

    private void BuildUI()
    {
        if (uiDocument == null || uiDocument.rootVisualElement == null || root != null)
        {
            return;
        }

        root = new VisualElement
        {
            name = "GameOverPanel",
            pickingMode = PickingMode.Position,
        };
        root.style.position = Position.Absolute;
        root.style.left = 0f;
        root.style.right = 0f;
        root.style.top = 0f;
        root.style.bottom = 0f;
        root.style.backgroundColor = new Color(0f, 0f, 0f, 0.72f);
        root.style.alignItems = Align.Center;
        root.style.justifyContent = Justify.Center;

        Label title = new(titleText)
        {
            name = "GameOverTitle",
        };
        title.style.position = Position.Absolute;
        title.style.top = Length.Percent(16f);
        title.style.width = Length.Percent(100f);
        title.style.unityTextAlign = TextAnchor.MiddleCenter;
        title.style.whiteSpace = WhiteSpace.Normal;
        title.style.fontSize = 72f;
        title.style.color = new Color(0.94f, 0.9f, 0.82f, 1f);
        title.style.unityFontStyleAndWeight = FontStyle.Bold;

        returnButton = new Button
        {
            name = "ReturnStartButton",
            text = returnButtonText,
        };
        returnButton.style.width = 420f;
        returnButton.style.height = 110f;
        returnButton.style.marginTop = 180f;
        returnButton.style.fontSize = 42f;
        returnButton.style.color = new Color(0.96f, 0.88f, 0.72f, 1f);
        returnButton.style.backgroundColor = new Color(0.12f, 0.09f, 0.07f, 0.92f);
        SetBorder(returnButton, new Color(0.8f, 0.62f, 0.34f, 1f), 3f);

        root.Add(title);
        root.Add(returnButton);
        uiDocument.rootVisualElement.Add(root);
    }

    private void RegisterCallbacks()
    {
        if (returnButton != null)
        {
            returnButton.clicked -= ReturnToStart;
            returnButton.clicked += ReturnToStart;
        }
    }

    private void UnregisterCallbacks()
    {
        if (returnButton != null)
        {
            returnButton.clicked -= ReturnToStart;
        }
    }

    private void ReturnToStart()
    {
        SetVisible(false);

        BattleManager battleManager = FindFirstObjectByType<BattleManager>();
        if (battleManager != null)
        {
            battleManager.StopBattleWithoutMapReturn();
        }

        GameStartUIController startUI = FindFirstObjectByType<GameStartUIController>(FindObjectsInactive.Include);
        if (startUI != null)
        {
            startUI.Open();
        }
    }

    private void SetVisible(bool visible)
    {
        if (root != null)
        {
            root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            root.BringToFront();
        }
    }

    private static void SetBorder(VisualElement element, Color color, float width)
    {
        element.style.borderTopColor = color;
        element.style.borderRightColor = color;
        element.style.borderBottomColor = color;
        element.style.borderLeftColor = color;
        element.style.borderTopWidth = width;
        element.style.borderRightWidth = width;
        element.style.borderBottomWidth = width;
        element.style.borderLeftWidth = width;
    }
}
