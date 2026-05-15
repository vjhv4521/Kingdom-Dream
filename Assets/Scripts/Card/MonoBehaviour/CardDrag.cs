using UnityEngine;
using UnityEngine.InputSystem;

public class CardDrag : MonoBehaviour
{
    [Header("Arrow")]
    public Material arrowLineMaterial;
    public Sprite arrowHeadSprite;
    public float lineWidth = 0.08f;
    public float arrowHeadSize = 0.45f;
    public int lineSortingOrder = 80;
    public int arrowHeadSortingOrder = 81;

    [Header("Target")]
    public LayerMask targetMask = ~0;
    public float targetSnapRadius = 0.8f;
    public bool IsDraggingAttackCard { get; private set; }

    private Card currentCard;
    private LineRenderer arrowLine;
    private SpriteRenderer arrowHead;
    private BattleManager battleManager;
    private Combatant currentTarget;
    private Vector3 arrowStartPosition;
    private bool hasCreatedArrow;

    private void Awake()
    {
        currentCard = GetComponent<Card>();
        battleManager = FindFirstObjectByType<BattleManager>();
    }

    public void BeginAttackDrag()
    {
        if (currentCard == null || currentCard.cardData == null || currentCard.cardData.CardType != CardType.Attack)
        {
            return;
        }

        IsDraggingAttackCard = true;
        currentCard.SetSelectedVisual(true);
        currentCard.isAnimating = true;
        arrowStartPosition = currentCard.originalPosition + Vector3.up * 0.65f;

        EnsureArrowCreated();
        SetArrowVisible(true);
        UpdateAttackDrag();
    }

    public void UpdateAttackDrag()
    {
        if (!IsDraggingAttackCard)
        {
            return;
        }

        Vector3 endPosition = GetMouseWorldPosition();
        currentTarget = FindTargetUnderMouse(endPosition);

        if (currentTarget != null)
        {
            endPosition = currentTarget.transform.position;
        }

        UpdateArrow(arrowStartPosition, endPosition);
    }

    public void EndAttackDrag()
    {
        if (!IsDraggingAttackCard)
        {
            return;
        }

        IsDraggingAttackCard = false;
        SetArrowVisible(false);

        if (currentTarget != null)
        {
            CardDeck cardDeck = FindFirstObjectByType<CardDeck>();
            if (cardDeck != null && cardDeck.TryPlayCard(currentCard, currentTarget))
            {
                currentCard.SetSelectedVisual(false);
                currentTarget = null;
                return;
            }
        }

        ReturnCardToHand();
        currentTarget = null;
    }

    public void CancelAttackDrag()
    {
        if (!IsDraggingAttackCard)
        {
            return;
        }

        IsDraggingAttackCard = false;
        currentTarget = null;
        SetArrowVisible(false);
        ReturnCardToHand();
    }

    private void EnsureArrowCreated()
    {
        if (hasCreatedArrow)
        {
            return;
        }

        GameObject lineObject = new("Attack Card Arrow Line");
        lineObject.transform.SetParent(transform, false);
        arrowLine = lineObject.AddComponent<LineRenderer>();
        arrowLine.positionCount = 2;
        arrowLine.useWorldSpace = true;
        arrowLine.startWidth = lineWidth;
        arrowLine.endWidth = lineWidth;
        arrowLine.numCapVertices = 4;
        arrowLine.sortingOrder = lineSortingOrder;

        if (arrowLineMaterial != null)
        {
            arrowLine.material = arrowLineMaterial;
        }

        GameObject headObject = new("Attack Card Arrow Head");
        headObject.transform.SetParent(transform, false);
        arrowHead = headObject.AddComponent<SpriteRenderer>();
        arrowHead.sprite = arrowHeadSprite;
        arrowHead.sortingOrder = arrowHeadSortingOrder;
        arrowHead.transform.localScale = Vector3.one * arrowHeadSize;

        hasCreatedArrow = true;
    }

    private void UpdateArrow(Vector3 startPosition, Vector3 endPosition)
    {
        if (arrowLine == null || arrowHead == null)
        {
            return;
        }

        startPosition.z = 0f;
        endPosition.z = 0f;

        Vector3 direction = endPosition - startPosition;
        if (direction.sqrMagnitude < 0.01f)
        {
            direction = Vector3.up;
            endPosition = startPosition + direction;
        }

        arrowLine.SetPosition(0, startPosition);
        arrowLine.SetPosition(1, endPosition);

        arrowHead.transform.position = endPosition;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        arrowHead.transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }

    private Combatant FindTargetUnderMouse(Vector3 mouseWorldPosition)
    {
        Collider2D hit = Physics2D.OverlapPoint(mouseWorldPosition, targetMask);
        Combatant combatant = hit != null ? hit.GetComponentInParent<Combatant>() : null;

        if (IsValidEnemyTarget(combatant))
        {
            return combatant;
        }

        Combatant enemy = battleManager != null ? battleManager.enemy : null;
        if (IsValidEnemyTarget(enemy) && Vector2.Distance(mouseWorldPosition, enemy.transform.position) <= targetSnapRadius)
        {
            return enemy;
        }

        return null;
    }

    private bool IsValidEnemyTarget(Combatant combatant)
    {
        return combatant != null
            && combatant != battleManager?.player
            && !combatant.isPlayer
            && combatant.CompareTag("Enemy");
    }

    private Vector3 GetMouseWorldPosition()
    {
        if (Mouse.current == null || Camera.main == null)
        {
            return transform.position;
        }

        Vector2 screenPosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -Camera.main.transform.position.z));
        worldPosition.z = 0f;
        return worldPosition;
    }

    private void ReturnCardToHand()
    {
        currentCard.isAnimating = false;
        currentCard.SetSelectedVisual(false);
    }

    private void SetArrowVisible(bool visible)
    {
        if (arrowLine != null)
        {
            arrowLine.enabled = visible;
        }

        if (arrowHead != null)
        {
            arrowHead.enabled = visible;
        }
    }
}
