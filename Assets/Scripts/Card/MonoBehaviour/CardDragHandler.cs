using UnityEngine;
using UnityEngine.EventSystems;

public class CardDragHandler : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [Header("Non Attack Play Area")]
    [Range(0f, 1f)]
    public float playAreaMinScreenYPercent = 0.5f;

    private Card currentCard;
    private CardDrag cardDrag;

    private bool canMove;
    private bool isAttackDrag;

    private void Awake()
    {
        currentCard = GetComponent<Card>();
        cardDrag = GetComponent<CardDrag>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        canMove = false;
        isAttackDrag = false;

        switch(currentCard.cardData.CardType)
        {
            case CardType.Attack:
                isAttackDrag = true;
                cardDrag?.BeginAttackDrag();
                break;
            case CardType.Defense:
            case CardType.Skill:
            case CardType.Abilities:
                canMove = true;
                currentCard.SetSelectedVisual(true);
                break;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isAttackDrag)
        {
            cardDrag?.UpdateAttackDrag();
            return;
        }

        if (canMove)
        {
            currentCard.isAnimating = true;
            Vector3 screenPos = new(eventData.position.x, eventData.position.y, -Camera.main.transform.position.z);
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
            worldPos.z = currentCard.originalPosition.z;
            currentCard.transform.position = worldPos;
        }
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        if (isAttackDrag)
        {
            cardDrag?.EndAttackDrag();
        }
        else if (canMove)
        {
            TryPlayNonAttackCard(eventData);
        }

        canMove = false;
        isAttackDrag = false;
    }

    private void TryPlayNonAttackCard(PointerEventData eventData)
    {
        CardDeck cardDeck = FindFirstObjectByType<CardDeck>();
        bool releasedInPlayArea = eventData.position.y >= Screen.height * playAreaMinScreenYPercent;

        if (releasedInPlayArea && cardDeck != null && cardDeck.TryPlayCard(currentCard))
        {
            return;
        }

        ReturnCardToHand();
    }

    private void ReturnCardToHand()
    {
        currentCard.isAnimating = false;
        currentCard.SetSelectedVisual(false);
    }
}
