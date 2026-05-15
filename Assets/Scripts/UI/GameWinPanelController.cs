using System;
using UnityEngine;
using UnityEngine.UIElements;

public class GameWinPanelController : MonoBehaviour
{
    [Header("References")]
    public UIDocument winDocument;
    public UIDocument upgradeDocument;
    public PlayerDeckRuntime playerDeckRuntime;

    [Header("Win Panel Names")]
    public string winRootName = "GameWinPanel";
    public string upgradeButtonName = "UpgradeCardButton";
    public string returnMapButtonName = "ReturnMapButton";

    [Header("Upgrade Panel Names")]
    public string upgradeRootName = "UpgatePanel";
    public string upgradeInstructionLabelName = "UpgradeInstructionLabel";
    public string cardContainerName = "CardContainer";
    public string confirmButtonName = "ConfirmUpgradeButton";
    public string upgradeInstructionFormat = "选择{0}张卡牌升级";
    public string remainingUpgradeInstructionFormat = "还可选择{0}张卡牌升级";

    [Header("Upgrade Card Layout")]
    public Vector2 cardSize = new(360f, 520f);
    public Vector2 cardMargin = new(55f, 32f);
    public int visibleColumns = 3;
    public Color selectedBorderColor = new(1f, 0.86f, 0.28f, 1f);
    public Color normalBorderColor = new(0.36f, 0.3f, 0.22f, 1f);

    private VisualElement winRoot;
    private Button upgradeButton;
    private Button returnMapButton;
    private VisualElement upgradeRoot;
    private Label upgradeInstructionLabel;
    private ScrollView cardScrollView;
    private VisualElement cardContainer;
    private Button confirmButton;
    private Vector2 runtimeCardSize;
    private Vector2 runtimeCardMargin;
    private Action returnMapCallback;
    private int selectedCardIndex = -1;
    private Button selectedCardButton;
    private bool hasUsedUpgrade;
    private int totalUpgradeCount;
    private int remainingUpgradeCount;

    private void Awake()
    {
        ResolveReferences();
        CacheElements();
        SetWinVisible(false);
        SetUpgradeVisible(false);
    }

    private void OnEnable()
    {
        ResolveReferences();
        CacheElements();
        RegisterCallbacks();
    }

    private void OnDisable()
    {
        UnregisterCallbacks();
    }

    public void Open(int upgradeCount, Action onReturnMap)
    {
        ResolveReferences();
        CacheElements();

        returnMapCallback = onReturnMap;
        totalUpgradeCount = Mathf.Max(0, upgradeCount);
        remainingUpgradeCount = totalUpgradeCount;
        hasUsedUpgrade = remainingUpgradeCount <= 0 || !HasUpgradeableCards();
        selectedCardIndex = -1;
        selectedCardButton = null;

        SetUpgradeVisible(false);
        SetWinVisible(true);
        RefreshWinButtons();
    }

    private void ResolveReferences()
    {
        if (playerDeckRuntime == null)
        {
            playerDeckRuntime = FindFirstObjectByType<PlayerDeckRuntime>();
        }

        UIDocument[] documents = FindObjectsByType<UIDocument>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (UIDocument document in documents)
        {
            if (document == null || document.rootVisualElement == null)
            {
                continue;
            }

            if (winDocument == null && document.rootVisualElement.Q<VisualElement>(winRootName) != null)
            {
                winDocument = document;
            }

            if (upgradeDocument == null && document.rootVisualElement.Q<VisualElement>(upgradeRootName) != null)
            {
                upgradeDocument = document;
            }
        }
    }

    private void CacheElements()
    {
        if (winDocument != null && winDocument.rootVisualElement != null)
        {
            winRoot = winDocument.rootVisualElement.Q<VisualElement>(winRootName) ?? winDocument.rootVisualElement;
            upgradeButton = winDocument.rootVisualElement.Q<Button>(upgradeButtonName);
            returnMapButton = winDocument.rootVisualElement.Q<Button>(returnMapButtonName);
        }

        if (upgradeDocument != null && upgradeDocument.rootVisualElement != null)
        {
            upgradeRoot = upgradeDocument.rootVisualElement.Q<VisualElement>(upgradeRootName) ?? upgradeDocument.rootVisualElement;
            upgradeInstructionLabel = upgradeDocument.rootVisualElement.Q<Label>(upgradeInstructionLabelName);
            cardScrollView = upgradeDocument.rootVisualElement.Q<ScrollView>("CardScrollView");
            cardContainer = upgradeDocument.rootVisualElement.Q<VisualElement>(cardContainerName);
            confirmButton = upgradeDocument.rootVisualElement.Q<Button>(confirmButtonName);
        }
    }

    private void RegisterCallbacks()
    {
        UnregisterCallbacks();

        if (upgradeButton != null)
        {
            upgradeButton.clicked += OpenUpgradePanel;
        }

        if (returnMapButton != null)
        {
            returnMapButton.clicked += ReturnToMap;
        }

        if (confirmButton != null)
        {
            confirmButton.clicked += ConfirmUpgrade;
        }
    }

    private void UnregisterCallbacks()
    {
        if (upgradeButton != null)
        {
            upgradeButton.clicked -= OpenUpgradePanel;
        }

        if (returnMapButton != null)
        {
            returnMapButton.clicked -= ReturnToMap;
        }

        if (confirmButton != null)
        {
            confirmButton.clicked -= ConfirmUpgrade;
        }
    }

    private void OpenUpgradePanel()
    {
        selectedCardIndex = -1;
        selectedCardButton = null;
        SetWinVisible(false);
        SetUpgradeVisible(true);

        if (upgradeRoot != null)
        {
            upgradeRoot.schedule.Execute(() =>
            {
                ApplyUpgradeLayout();
                BuildUpgradeCards();
                RefreshConfirmButton();
            }).ExecuteLater(0);
            return;
        }

        ApplyUpgradeLayout();
        BuildUpgradeCards();
        RefreshConfirmButton();
    }

    private void BuildUpgradeCards()
    {
        if (cardContainer == null || playerDeckRuntime == null)
        {
            return;
        }

        playerDeckRuntime.InitializeIfNeeded();
        cardContainer.Clear();
        RefreshUpgradeInstruction();

        for (int i = 0; i < playerDeckRuntime.cards.Count; i++)
        {
            if (!playerDeckRuntime.CanUpgradeCard(i))
            {
                continue;
            }

            cardContainer.Add(CreateUpgradeCardButton(i, playerDeckRuntime.cards[i]));
        }
    }

    private Button CreateUpgradeCardButton(int cardIndex, CardDataSO cardData)
    {
        Button button = new();
        Vector2 effectiveCardSize = runtimeCardSize.x > 0f ? runtimeCardSize : cardSize;
        Vector2 effectiveCardMargin = runtimeCardMargin.x > 0f ? runtimeCardMargin : cardMargin;

        button.style.width = effectiveCardSize.x;
        button.style.height = effectiveCardSize.y;
        button.style.marginRight = effectiveCardMargin.x;
        button.style.marginBottom = effectiveCardMargin.y;
        button.style.paddingLeft = 0f;
        button.style.paddingRight = 0f;
        button.style.paddingTop = 0f;
        button.style.paddingBottom = 0f;
        button.style.flexDirection = FlexDirection.Column;
        button.style.backgroundColor = new Color(0.08f, 0.08f, 0.08f, 0.92f);
        SetCardButtonBorder(button, normalBorderColor, 4f);

        button.clicked += () => SelectCard(cardIndex, button);

        Label cost = new(cardData.CardCost.ToString());
        cost.style.position = Position.Absolute;
        float scale = effectiveCardSize.x / 360f;

        cost.style.left = 14f * scale;
        cost.style.top = 10f * scale;
        cost.style.width = 42f * scale;
        cost.style.height = 42f * scale;
        cost.style.fontSize = 25f * scale;
        cost.style.unityTextAlign = TextAnchor.MiddleCenter;
        cost.style.color = Color.white;
        button.Add(cost);

        Label name = new(string.IsNullOrEmpty(cardData.CardName) ? cardData.name : cardData.CardName);
        name.style.height = 58f * scale;
        name.style.fontSize = 28f * scale;
        name.style.unityTextAlign = TextAnchor.MiddleCenter;
        name.style.color = new Color(0.95f, 0.9f, 0.76f, 1f);
        button.Add(name);

        VisualElement art = new();
        art.style.height = effectiveCardSize.y * 0.56f;
        art.style.marginLeft = 24f * scale;
        art.style.marginRight = 24f * scale;
        art.style.backgroundColor = Color.black;
        art.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
        if (cardData.CardImage != null)
        {
            art.style.backgroundImage = new StyleBackground(cardData.CardImage);
        }

        button.Add(art);

        Label type = new(cardData.CardType.ToString());
        type.style.height = 40f * scale;
        type.style.fontSize = 22f * scale;
        type.style.unityTextAlign = TextAnchor.MiddleCenter;
        type.style.color = new Color(0.9f, 0.82f, 0.68f, 1f);
        button.Add(type);

        Label desc = new(cardData.CardDescription);
        desc.style.height = effectiveCardSize.y * 0.22f;
        desc.style.marginLeft = 18f * scale;
        desc.style.marginRight = 18f * scale;
        desc.style.whiteSpace = WhiteSpace.Normal;
        desc.style.fontSize = 22f * scale;
        desc.style.unityTextAlign = TextAnchor.MiddleCenter;
        desc.style.color = new Color(0.16f, 0.08f, 0.04f, 1f);
        desc.style.backgroundColor = new Color(0.78f, 0.53f, 0.38f, 1f);
        button.Add(desc);

        return button;
    }

    private void SelectCard(int cardIndex, Button button)
    {
        selectedCardIndex = cardIndex;

        if (selectedCardButton != null)
        {
            SetCardButtonBorder(selectedCardButton, normalBorderColor, 4f);
        }

        selectedCardButton = button;
        if (selectedCardButton != null)
        {
            SetCardButtonBorder(selectedCardButton, selectedBorderColor, 8f);
        }

        RefreshConfirmButton();
    }

    private void ConfirmUpgrade()
    {
        if (playerDeckRuntime == null || selectedCardIndex < 0 || !playerDeckRuntime.UpgradeCard(selectedCardIndex))
        {
            return;
        }

        remainingUpgradeCount = Mathf.Max(0, remainingUpgradeCount - 1);
        selectedCardIndex = -1;
        selectedCardButton = null;

        if (remainingUpgradeCount <= 0 || !HasUpgradeableCards())
        {
            hasUsedUpgrade = true;
            SetUpgradeVisible(false);
            SetWinVisible(true);
            RefreshWinButtons();
            return;
        }

        BuildUpgradeCards();
        RefreshConfirmButton();
    }

    private void ReturnToMap()
    {
        SetWinVisible(false);
        SetUpgradeVisible(false);
        Action callback = returnMapCallback;
        returnMapCallback = null;
        callback?.Invoke();
    }

    private void RefreshWinButtons()
    {
        if (upgradeButton != null)
        {
            upgradeButton.style.display = hasUsedUpgrade ? DisplayStyle.None : DisplayStyle.Flex;
            if (!hasUsedUpgrade && remainingUpgradeCount > 0)
            {
                upgradeButton.text = string.Format(upgradeInstructionFormat, remainingUpgradeCount);
            }
        }
    }

    private void RefreshConfirmButton()
    {
        if (confirmButton != null)
        {
            confirmButton.SetEnabled(selectedCardIndex >= 0);
        }
    }

    private bool HasUpgradeableCards()
    {
        if (playerDeckRuntime == null)
        {
            return false;
        }

        playerDeckRuntime.InitializeIfNeeded();
        for (int i = 0; i < playerDeckRuntime.cards.Count; i++)
        {
            if (playerDeckRuntime.CanUpgradeCard(i))
            {
                return true;
            }
        }

        return false;
    }

    private void SetWinVisible(bool visible)
    {
        if (winDocument != null && winDocument.rootVisualElement != null)
        {
            winDocument.rootVisualElement.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    private void SetUpgradeVisible(bool visible)
    {
        if (upgradeDocument != null && upgradeDocument.rootVisualElement != null)
        {
            upgradeDocument.rootVisualElement.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    private void ApplyUpgradeLayout()
    {
        if (upgradeRoot == null || cardScrollView == null || confirmButton == null)
        {
            return;
        }

        float rootWidth = upgradeRoot.resolvedStyle.width > 1f ? upgradeRoot.resolvedStyle.width : Screen.width;
        float rootHeight = upgradeRoot.resolvedStyle.height > 1f ? upgradeRoot.resolvedStyle.height : Screen.height;

        float scrollLeft = rootWidth * 0.09f;
        float scrollTop = rootHeight * 0.19f;
        float scrollWidth = rootWidth * 0.82f;
        float scrollHeight = rootHeight * 0.64f;

        if (upgradeInstructionLabel != null)
        {
            upgradeInstructionLabel.style.left = rootWidth * 0.12f;
            upgradeInstructionLabel.style.top = rootHeight * 0.08f;
            upgradeInstructionLabel.style.width = rootWidth * 0.76f;
            upgradeInstructionLabel.style.height = rootHeight * 0.08f;
            upgradeInstructionLabel.style.fontSize = Mathf.Max(34f, rootHeight * 0.045f);
        }

        cardScrollView.style.left = scrollLeft;
        cardScrollView.style.top = scrollTop;
        cardScrollView.style.width = scrollWidth;
        cardScrollView.style.height = scrollHeight;

        runtimeCardMargin = new Vector2(Mathf.Max(18f, scrollWidth * 0.025f), Mathf.Max(22f, rootHeight * 0.035f));
        int columns = Mathf.Max(1, visibleColumns);
        float availableCardWidth = scrollWidth - 24f - runtimeCardMargin.x * (columns - 1);
        float cardWidth = availableCardWidth / columns;
        float cardHeight = Mathf.Min(scrollHeight * 0.86f, cardWidth * 1.45f);
        runtimeCardSize = new Vector2(cardWidth, cardHeight);

        float buttonWidth = rootWidth * 0.18f;
        float buttonHeight = rootHeight * 0.075f;
        confirmButton.style.width = buttonWidth;
        confirmButton.style.height = buttonHeight;
        confirmButton.style.left = rootWidth * 0.5f - buttonWidth * 0.5f;
        confirmButton.style.top = rootHeight * 0.88f;
        confirmButton.style.fontSize = Mathf.Max(24f, buttonHeight * 0.45f);
    }

    private void RefreshUpgradeInstruction()
    {
        if (upgradeInstructionLabel == null)
        {
            return;
        }

        if (remainingUpgradeCount == totalUpgradeCount)
        {
            upgradeInstructionLabel.text = string.Format(upgradeInstructionFormat, totalUpgradeCount);
        }
        else
        {
            upgradeInstructionLabel.text = string.Format(remainingUpgradeInstructionFormat, remainingUpgradeCount);
        }
    }

    private void SetCardButtonBorder(Button button, Color color, float width)
    {
        button.style.borderTopColor = color;
        button.style.borderRightColor = color;
        button.style.borderBottomColor = color;
        button.style.borderLeftColor = color;
        button.style.borderTopWidth = width;
        button.style.borderRightWidth = width;
        button.style.borderBottomWidth = width;
        button.style.borderLeftWidth = width;
    }
}
