using UnityEngine;
using UnityEngine.UIElements;

public class GameplayPanelController : MonoBehaviour
{
    [Header("References")]
    public UIDocument uiDocument;
    public BattleManager battleManager;
    public CardDeck cardDeck;

    [Header("Element Names")]
    public string rootName = "Base";
    public string turnLabelName = "TurnLabel";
    public string energyLabelName = "EnergyCount";
    public string handCountLabelName = "CardCount";
    public string discardCountLabelName = "DrawCardCount";
    public string endTurnButtonName = "EndTurn";

    [Header("Text")]
    public string playerTurnText = "玩家回合";
    public string enemyTurnText = "怪物回合";
    public string noCardMessage = "没有牌可以抽取了";
    public float messageDuration = 1.5f;

    private VisualElement documentRoot;
    private VisualElement root;
    private Label turnLabel;
    private Label energyLabel;
    private Label handCountLabel;
    private Label discardCountLabel;
    private Button endTurnButton;
    private CardDeck subscribedCardDeck;
    private float messageUntilTime;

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

    private void Update()
    {
        Refresh();
    }

    public void Bind(BattleManager manager, CardDeck deck)
    {
        battleManager = manager;
        cardDeck = deck;
        ResolveReferences();
        CacheElements();
        RegisterCallbacks();
        Refresh();
    }

    public void SetVisible(bool visible)
    {
        ResolveReferences();
        CacheElements();

        if (documentRoot != null)
        {
            documentRoot.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    public void Refresh()
    {
        if (battleManager == null)
        {
            return;
        }

        CacheElements();
        UpdateTurn();
        UpdateEnergy();
        UpdatePileCounts();
        UpdateEndTurnButton();
    }

    public void ShowNoCardsMessage()
    {
        if (turnLabel == null)
        {
            CacheElements();
        }

        if (turnLabel != null)
        {
            turnLabel.text = noCardMessage;
            turnLabel.style.color = Color.yellow;
            messageUntilTime = Time.time + messageDuration;
        }
    }

    private void ResolveReferences()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }

        if (battleManager == null)
        {
            battleManager = FindFirstObjectByType<BattleManager>();
        }

        if (cardDeck == null)
        {
            cardDeck = FindFirstObjectByType<CardDeck>();
        }
    }

    private void CacheElements()
    {
        if (uiDocument == null || uiDocument.rootVisualElement == null)
        {
            return;
        }

        documentRoot = uiDocument.rootVisualElement;
        root = documentRoot.Q<VisualElement>(rootName) ?? documentRoot;
        turnLabel = documentRoot.Q<Label>(turnLabelName);
        energyLabel = documentRoot.Q<Label>(energyLabelName);
        handCountLabel = documentRoot.Q<Label>(handCountLabelName);
        discardCountLabel = documentRoot.Q<Label>(discardCountLabelName);
        endTurnButton = documentRoot.Q<Button>(endTurnButtonName);

        if (endTurnButton != null)
        {
            endTurnButton.pickingMode = PickingMode.Position;
            endTurnButton.style.backgroundColor = Color.clear;
            endTurnButton.style.borderTopWidth = 0f;
            endTurnButton.style.borderRightWidth = 0f;
            endTurnButton.style.borderBottomWidth = 0f;
            endTurnButton.style.borderLeftWidth = 0f;
        }
    }

    private void RegisterCallbacks()
    {
        UnregisterCallbacks();

        if (endTurnButton != null)
        {
            endTurnButton.clicked += OnEndTurnClicked;
        }

        if (cardDeck != null)
        {
            cardDeck.NoCardsAvailable += ShowNoCardsMessage;
            subscribedCardDeck = cardDeck;
        }
    }

    private void UnregisterCallbacks()
    {
        if (endTurnButton != null)
        {
            endTurnButton.clicked -= OnEndTurnClicked;
        }

        if (subscribedCardDeck != null)
        {
            subscribedCardDeck.NoCardsAvailable -= ShowNoCardsMessage;
            subscribedCardDeck = null;
        }
    }

    private void OnEndTurnClicked()
    {
        battleManager?.EndPlayerTurn();
        Refresh();
    }

    private void UpdateTurn()
    {
        if (turnLabel == null)
        {
            return;
        }

        if (Time.time < messageUntilTime)
        {
            return;
        }

        switch (battleManager.battleState)
        {
            case BattleState.PlayerTurn:
                turnLabel.text = playerTurnText;
                turnLabel.style.color = Color.white;
                break;
            case BattleState.EnemyTurn:
                turnLabel.text = enemyTurnText;
                turnLabel.style.color = Color.red;
                break;
            default:
                turnLabel.text = string.Empty;
                break;
        }
    }

    private void UpdateEnergy()
    {
        if (energyLabel != null)
        {
            energyLabel.text = $"{battleManager.currentEnergy}/{battleManager.CurrentTurnMaxEnergy}";
        }
    }

    private void UpdatePileCounts()
    {
        if (cardDeck == null)
        {
            return;
        }

        if (handCountLabel != null)
        {
            handCountLabel.text = cardDeck.HandCount.ToString();
        }

        if (discardCountLabel != null)
        {
            discardCountLabel.text = cardDeck.DiscardDeckCount.ToString();
        }
    }

    private void UpdateEndTurnButton()
    {
        if (endTurnButton == null)
        {
            return;
        }

        bool isPlayerTurn = battleManager.battleState == BattleState.PlayerTurn;
        endTurnButton.SetEnabled(isPlayerTurn);
        endTurnButton.style.display = isPlayerTurn || battleManager.battleState == BattleState.EnemyTurn
            ? DisplayStyle.Flex
            : DisplayStyle.None;
    }
}
