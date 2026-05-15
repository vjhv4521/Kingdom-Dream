using System;
using UnityEngine;
using UnityEngine.UIElements;

public class CardUpgradeRewardUI : MonoBehaviour
{
    [Header("References")]
    public UIDocument uiDocument;
    public PlayerDeckRuntime playerDeckRuntime;

    [Header("Element Names")]
    public string rootName = "UpgradeRewardRoot";
    public string titleLabelName = "UpgradeTitle";
    public string countLabelName = "UpgradeCountLabel";
    public string cardListName = "CardList";
    public string skipButtonName = "SkipButton";

    [Header("Text")]
    public string titleText = "Choose a card to upgrade";
    public string countTextFormat = "Remaining upgrades: {0}";
    public string noCardsText = "No cards can be upgraded.";

    private VisualElement root;
    private Label titleLabel;
    private Label countLabel;
    private VisualElement cardList;
    private Button skipButton;
    private int remainingUpgradeCount;
    private Action completedCallback;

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
    }

    private void OnDisable()
    {
        UnregisterCallbacks();
    }

    public void Open(int upgradeCount, Action onCompleted)
    {
        ResolveReferences();
        CacheElements();

        remainingUpgradeCount = Mathf.Max(0, upgradeCount);
        completedCallback = onCompleted;

        if (playerDeckRuntime == null || remainingUpgradeCount <= 0)
        {
            Complete();
            return;
        }

        playerDeckRuntime.InitializeIfNeeded();
        SetVisible(true);
        Refresh();
    }

    public void SetVisible(bool visible)
    {
        if (root == null)
        {
            CacheElements();
        }

        if (root != null)
        {
            root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    private void ResolveReferences()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }

        if (playerDeckRuntime == null)
        {
            playerDeckRuntime = FindFirstObjectByType<PlayerDeckRuntime>();
        }
    }

    private void CacheElements()
    {
        if (uiDocument == null || uiDocument.rootVisualElement == null)
        {
            return;
        }

        root = uiDocument.rootVisualElement.Q<VisualElement>(rootName) ?? uiDocument.rootVisualElement;
        titleLabel = uiDocument.rootVisualElement.Q<Label>(titleLabelName);
        countLabel = uiDocument.rootVisualElement.Q<Label>(countLabelName);
        cardList = uiDocument.rootVisualElement.Q<VisualElement>(cardListName);
        skipButton = uiDocument.rootVisualElement.Q<Button>(skipButtonName);
    }

    private void RegisterCallbacks()
    {
        UnregisterCallbacks();

        if (skipButton != null)
        {
            skipButton.clicked += Complete;
        }
    }

    private void UnregisterCallbacks()
    {
        if (skipButton != null)
        {
            skipButton.clicked -= Complete;
        }
    }

    private void Refresh()
    {
        if (titleLabel != null)
        {
            titleLabel.text = titleText;
        }

        if (countLabel != null)
        {
            countLabel.text = string.Format(countTextFormat, remainingUpgradeCount);
        }

        if (cardList == null)
        {
            return;
        }

        cardList.Clear();

        int upgradeableCount = 0;
        for (int i = 0; i < playerDeckRuntime.cards.Count; i++)
        {
            if (!playerDeckRuntime.CanUpgradeCard(i))
            {
                continue;
            }

            upgradeableCount++;
            cardList.Add(CreateCardButton(i, playerDeckRuntime.cards[i]));
        }

        if (upgradeableCount <= 0)
        {
            Label emptyLabel = new(noCardsText);
            emptyLabel.AddToClassList("upgrade-empty");
            cardList.Add(emptyLabel);
        }
    }

    private Button CreateCardButton(int cardIndex, CardDataSO cardData)
    {
        Button button = new(() => UpgradeCard(cardIndex));
        button.AddToClassList("upgrade-card");

        Label nameLabel = new(cardData.CardName);
        nameLabel.AddToClassList("upgrade-card-name");
        button.Add(nameLabel);

        Label descriptionLabel = new(GetUpgradeDescription(cardData));
        descriptionLabel.AddToClassList("upgrade-card-description");
        button.Add(descriptionLabel);

        return button;
    }

    private string GetUpgradeDescription(CardDataSO cardData)
    {
        CardDataSO upgradedCard = cardData.upgradedCard;
        if (upgradedCard == null)
        {
            return string.Empty;
        }

        string currentName = string.IsNullOrEmpty(cardData.CardName) ? cardData.name : cardData.CardName;
        string upgradedName = string.IsNullOrEmpty(upgradedCard.CardName) ? upgradedCard.name : upgradedCard.CardName;
        return $"{currentName} -> {upgradedName}";
    }

    private void UpgradeCard(int cardIndex)
    {
        if (remainingUpgradeCount <= 0 || playerDeckRuntime == null)
        {
            return;
        }

        if (!playerDeckRuntime.UpgradeCard(cardIndex))
        {
            Refresh();
            return;
        }

        remainingUpgradeCount--;
        if (remainingUpgradeCount <= 0)
        {
            Complete();
            return;
        }

        Refresh();
    }

    private void Complete()
    {
        SetVisible(false);
        Action callback = completedCallback;
        completedCallback = null;
        callback?.Invoke();
    }
}
