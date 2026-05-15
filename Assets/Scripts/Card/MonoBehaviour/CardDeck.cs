using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class CardDeck : MonoBehaviour
{
    public CardManager cardManager;
    public CardLayoutManager cardLayoutManager;
    public BattleManager battleManager;
    public PlayerDeckRuntime playerDeckRuntime;

    [Header("Deck Settings")]
    public bool initializeOnStart;
    public int defaultDrawAmount = 3;

    [Header("Pile UI")]
    public TMP_Text drawDeckCountText;
    public TMP_Text discardDeckCountText;

    [Header("Draw Animation")]
    public Vector3 deckPosition = Vector3.zero;
    public Vector3 discardPosition = new(8f, -4f, 0f);
    public float cardMoveDuration = 0.75f;
    public float discardMoveDuration = 0.35f;
    public float handRelayoutDuration = 0.3f;
    public float drawInterval = 0.2f;
    public float spawnScale = 0.7f;
    public float handCardScale = 0.72f;
    public Ease drawEase = Ease.OutCubic;
    public Ease relayoutEase = Ease.OutQuad;

    private readonly List<CardDataSO> drawDeck = new();
    private readonly List<CardDataSO> discardDeck = new();
    private readonly List<Card> handCardObjectList = new();

    private Sequence drawSequence;
    private Card hoveredCard;
    private bool isBattleActive;

    public int DrawDeckCount => drawDeck.Count;
    public int DiscardDeckCount => discardDeck.Count;
    public int HandCount => handCardObjectList.Count;
    public event System.Action NoCardsAvailable;

    private void Start()
    {
        SetBattleActive(initializeOnStart);

        if (initializeOnStart)
        {
            InitializeCardDeck();
        }
    }

    private void Update()
    {
        if (!isBattleActive)
        {
            return;
        }

        UpdateHoveredCard();

        // Cards are played by dragging through CardDragHandler, not by click release.
    }

    public void InitializeCardDeck()
    {
        SetBattleActive(true);
        drawDeck.Clear();
        discardDeck.Clear();

        ResolvePlayerDeckRuntime();

        if (playerDeckRuntime != null)
        {
            playerDeckRuntime.InitializeIfNeeded();
            foreach (CardDataSO cardData in playerDeckRuntime.cards)
            {
                if (cardData != null)
                {
                    drawDeck.Add(cardData);
                }
            }

            UpdatePileUI();
            return;
        }

        if (cardManager == null || cardManager.currentCardLibrary == null)
        {
            Debug.LogError("CardDeck is missing PlayerDeckRuntime, CardManager, or currentCardLibrary.");
            return;
        }

        foreach (CardLibraryEntry entry in cardManager.currentCardLibrary.CardLibraryList)
        {
            for (int i = 0; i < entry.CardCount; i++)
            {
                if (entry.cardData != null)
                {
                    drawDeck.Add(entry.cardData);
                }
            }
        }

        UpdatePileUI();
    }

    [ContextMenu("Test Draw Card")]
    public void TestDrawCard()
    {
        DrawCard(defaultDrawAmount);
    }

    public bool DrawCard(int amount)
    {
        if (!isBattleActive)
        {
            return false;
        }

        if (cardManager == null)
        {
            Debug.LogError("CardDeck is missing CardManager.");
            return false;
        }

        if (cardLayoutManager == null)
        {
            Debug.LogError("CardDeck is missing CardLayoutManager.");
            return false;
        }

        drawSequence?.Kill();
        drawSequence = DOTween.Sequence();

        List<CardDataSO> cardsToDraw = CollectCardsToDraw(amount);
        if (cardsToDraw.Count <= 0)
        {
            UpdatePileUI();
            return false;
        }

        for (int i = 0; i < cardsToDraw.Count; i++)
        {
            CardDataSO currentCardData = cardsToDraw[i];

            GameObject cardObject = cardManager.GetCard();
            Card card = cardObject.GetComponent<Card>();

            if (card == null)
            {
                Debug.LogError("Pooled card object is missing Card component.");
                continue;
            }

            card.Init(currentCardData);
            PrepareDrawnCard(card);
            handCardObjectList.Add(card);

            Card animatedCard = card;
            int handCountAfterDraw = handCardObjectList.Count;

            drawSequence.AppendCallback(() => UpdateExistingCardsLayout(animatedCard, handCountAfterDraw));
            drawSequence.AppendCallback(() => PlayDrawTween(animatedCard, handCountAfterDraw));
            drawSequence.AppendInterval(cardMoveDuration);
            drawSequence.AppendInterval(drawInterval);
        }

        UpdatePileUI();
        return cardsToDraw.Count == amount;
    }

    public void PlayCard(Card card)
    {
        TryPlayCard(card);
    }

    public bool TryPlayCard(Card card)
    {
        return TryPlayCard(card, null);
    }

    public bool TryPlayCard(Card card, Combatant target)
    {
        if (!isBattleActive)
        {
            return false;
        }

        if (card == null || !handCardObjectList.Contains(card))
        {
            return false;
        }

        if (battleManager != null && !battleManager.TryPlayCard(card.cardData, target))
        {
            return false;
        }

        DiscardCard(card);
        return true;
    }

    public void DiscardCard(Card card)
    {
        DiscardCard(card, true);
    }

    private void DiscardCard(Card card, bool addToDiscardPile)
    {
        if (card == null || !handCardObjectList.Contains(card))
        {
            return;
        }

        if (hoveredCard == card)
        {
            hoveredCard.SetHovered(false);
            hoveredCard = null;
        }

        card.Clicked -= PlayCard;
        handCardObjectList.Remove(card);

        if (addToDiscardPile && card.cardData != null)
        {
            discardDeck.Add(card.cardData);
        }

        card.isAnimating = true;
        card.transform.DOKill();

        Sequence discardSequence = DOTween.Sequence();
        discardSequence.Append(card.transform.DOMove(discardPosition, discardMoveDuration).SetEase(Ease.InCubic));
        discardSequence.Join(card.transform.DOScale(Vector3.one * spawnScale, discardMoveDuration).SetEase(Ease.InCubic));
        discardSequence.OnComplete(() =>
        {
            card.isAnimating = false;
            cardManager.ReturnCard(card.gameObject);
        });

        RelayoutHand();
        UpdatePileUI();
    }

    public void DiscardHand()
    {
        for (int i = handCardObjectList.Count - 1; i >= 0; i--)
        {
            DiscardCard(handCardObjectList[i]);
        }
    }

    public void EndBattle()
    {
        DiscardHand();
        drawSequence?.Kill();
        drawDeck.Clear();
        discardDeck.Clear();
        SetBattleActive(false);
        UpdatePileUI();
    }

    private List<CardDataSO> CollectCardsToDraw(int amount)
    {
        List<CardDataSO> cardsToDraw = new();

        if (amount <= 0)
        {
            return cardsToDraw;
        }

        int remainingAmount = amount;

        DrawRandomCardsInto(cardsToDraw, ref remainingAmount);

        if (remainingAmount > 0 && discardDeck.Count > 0)
        {
            drawDeck.AddRange(discardDeck);
            discardDeck.Clear();
            DrawRandomCardsInto(cardsToDraw, ref remainingAmount);
        }

        if (remainingAmount > 0)
        {
            Debug.LogWarning("Draw deck and discard deck do not have enough cards. Cannot continue drawing.");
            NoCardsAvailable?.Invoke();
        }

        return cardsToDraw;
    }

    private void DrawRandomCardsInto(List<CardDataSO> targetCards, ref int remainingAmount)
    {
        while (remainingAmount > 0 && drawDeck.Count > 0)
        {
            int randomIndex = Random.Range(0, drawDeck.Count);
            targetCards.Add(drawDeck[randomIndex]);
            drawDeck.RemoveAt(randomIndex);
            remainingAmount--;
        }
    }

    private void PrepareDrawnCard(Card card)
    {
        card.Clicked -= PlayCard;
        card.Clicked += PlayCard;
        card.isAnimating = true;
        card.transform.DOKill();
        card.transform.SetPositionAndRotation(deckPosition, Quaternion.identity);
        card.transform.localScale = Vector3.one * spawnScale;

        SortingGroup sortingGroup = card.GetComponent<SortingGroup>();
        if (sortingGroup != null)
        {
            sortingGroup.sortingOrder = handCardObjectList.Count;
        }
    }

    private void PlayDrawTween(Card drawnCard, int totalCards)
    {
        int drawnCardIndex = handCardObjectList.IndexOf(drawnCard);
        if (drawnCardIndex < 0)
        {
            return;
        }

        int currentTotalCards = handCardObjectList.Count;
        CardTransform cardTransform = cardLayoutManager.GetCardTransform(drawnCardIndex, currentTotalCards);
        UpdateCardSortingOrder(drawnCard, drawnCardIndex);
        drawnCard.UpdatePositionRatation(cardTransform.pos, cardTransform.rotation);

        drawnCard.transform.DOKill();
        drawnCard.isAnimating = true;

        Sequence cardSequence = DOTween.Sequence();
        cardSequence.Append(drawnCard.transform.DOMove(cardTransform.pos, cardMoveDuration).SetEase(drawEase));
        cardSequence.Join(drawnCard.transform.DORotateQuaternion(cardTransform.rotation, cardMoveDuration).SetEase(drawEase));
        cardSequence.Join(drawnCard.transform.DOScale(Vector3.one * handCardScale, cardMoveDuration).SetEase(drawEase));
        cardSequence.OnComplete(() => drawnCard.isAnimating = false);
    }

    private void UpdateExistingCardsLayout(Card drawnCard, int totalCards)
    {
        int currentTotalCards = Mathf.Min(totalCards, handCardObjectList.Count);
        for (int i = 0; i < currentTotalCards; i++)
        {
            Card currentCard = handCardObjectList[i];
            CardTransform cardTransform = cardLayoutManager.GetCardTransform(i, currentTotalCards);
            UpdateCardSortingOrder(currentCard, i);
            currentCard.UpdatePositionRatation(cardTransform.pos, cardTransform.rotation);

            currentCard.transform.DOKill();

            if (currentCard != drawnCard)
            {
                currentCard.isAnimating = true;
                Sequence relayoutSequence = DOTween.Sequence();
                relayoutSequence.Append(currentCard.transform.DOMove(cardTransform.pos, handRelayoutDuration).SetEase(relayoutEase));
                relayoutSequence.Join(currentCard.transform.DORotateQuaternion(cardTransform.rotation, handRelayoutDuration).SetEase(relayoutEase));
                relayoutSequence.Join(currentCard.transform.DOScale(Vector3.one * handCardScale, handRelayoutDuration).SetEase(relayoutEase));
                relayoutSequence.OnComplete(() => currentCard.isAnimating = false);
            }
            else
            {
                currentCard.transform.localScale = Vector3.one * handCardScale;
            }
        }
    }

    private void RelayoutHand()
    {
        if (hoveredCard != null)
        {
            hoveredCard.SetHovered(false);
            hoveredCard = null;
        }

        for (int i = 0; i < handCardObjectList.Count; i++)
        {
            Card currentCard = handCardObjectList[i];
            CardTransform cardTransform = cardLayoutManager.GetCardTransform(i, handCardObjectList.Count);
            UpdateCardSortingOrder(currentCard, i);
            currentCard.UpdatePositionRatation(cardTransform.pos, cardTransform.rotation);

            currentCard.transform.DOKill();
            currentCard.isAnimating = true;

            Sequence relayoutSequence = DOTween.Sequence();
            relayoutSequence.Append(currentCard.transform.DOMove(cardTransform.pos, handRelayoutDuration).SetEase(relayoutEase));
            relayoutSequence.Join(currentCard.transform.DORotateQuaternion(cardTransform.rotation, handRelayoutDuration).SetEase(relayoutEase));
            relayoutSequence.Join(currentCard.transform.DOScale(Vector3.one * handCardScale, handRelayoutDuration).SetEase(relayoutEase));
            relayoutSequence.OnComplete(() => currentCard.isAnimating = false);
        }
    }

    private void UpdateCardSortingOrder(Card card, int sortingOrder)
    {
        SortingGroup sortingGroup = card.GetComponent<SortingGroup>();
        if (sortingGroup != null)
        {
            sortingGroup.sortingOrder = sortingOrder;
        }
    }

    private void UpdateHoveredCard()
    {
        Card topCard = GetTopHandCardUnderMouse();
        if (topCard == hoveredCard)
        {
            return;
        }

        if (hoveredCard != null)
        {
            hoveredCard.SetHovered(false);
        }

        hoveredCard = topCard;

        if (hoveredCard != null)
        {
            hoveredCard.SetHovered(true);
        }
    }

    private Card GetTopHandCardUnderMouse()
    {
        if (Mouse.current == null || Camera.main == null)
        {
            return null;
        }

        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D[] hits = Physics2D.OverlapPointAll(mousePosition);

        Card topCard = null;
        int topSortingOrder = int.MinValue;

        foreach (Collider2D hit in hits)
        {
            Card card = hit.GetComponentInParent<Card>();
            if (card == null || card.isAnimating || !handCardObjectList.Contains(card))
            {
                continue;
            }

            int sortingOrder = card.GetSortingOrder();
            if (sortingOrder > topSortingOrder)
            {
                topSortingOrder = sortingOrder;
                topCard = card;
            }
        }

        return topCard;
    }

    private bool CanClickPlayHoveredCard()
    {
        return battleManager != null
            && battleManager.battleState == BattleState.PlayerTurn
            && hoveredCard != null
            && hoveredCard.cardData != null
            && battleManager.currentEnergy >= hoveredCard.cardData.CardCost;
    }

    private void UpdatePileUI()
    {
        if (drawDeckCountText != null)
        {
            drawDeckCountText.text = drawDeck.Count.ToString();
        }

        if (discardDeckCountText != null)
        {
            discardDeckCountText.text = discardDeck.Count.ToString();
        }
    }

    public void SetBattleActive(bool active)
    {
        isBattleActive = active;

        if (!active && hoveredCard != null)
        {
            hoveredCard.SetHovered(false);
            hoveredCard = null;
        }

        SetPileUIVisible(active);
    }

    private void SetPileUIVisible(bool visible)
    {
        if (drawDeckCountText != null)
        {
            drawDeckCountText.gameObject.SetActive(visible);
        }

        if (discardDeckCountText != null)
        {
            discardDeckCountText.gameObject.SetActive(visible);
        }
    }

    private void ResolvePlayerDeckRuntime()
    {
        if (playerDeckRuntime == null)
        {
            playerDeckRuntime = FindFirstObjectByType<PlayerDeckRuntime>();
        }
    }
}
