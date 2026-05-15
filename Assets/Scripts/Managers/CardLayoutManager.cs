using System.Collections.Generic;
using UnityEngine;

public class CardLayoutManager : MonoBehaviour
{
    [Header("Layout Mode")]
    public bool isHorizontal = true;

    [Header("Horizontal Layout")]
    public float maxWidth = 7f;
    public float cardSpacing = 2f;

    [Header("Fan Layout")]
    public float fanWidth = 7f;
    public float fanArcHeight = 1.2f;
    public float maxFanAngle = 20f;

    [Header("Shared")]
    public Vector3 centerPoint;

    [SerializeField]
    private List<Vector3> cardPositions = new();

    [SerializeField]
    private List<Quaternion> cardRotations = new();

    public CardTransform GetCardTransform(int index, int totalCards)
    {
        CalculatePosition(totalCards);
        return new CardTransform(cardPositions[index], cardRotations[index]);
    }

    private void CalculatePosition(int numberOfCards)
    {
        cardPositions.Clear();
        cardRotations.Clear();

        if (numberOfCards <= 0)
        {
            return;
        }

        if (isHorizontal)
        {
            CalculateHorizontalLayout(numberOfCards);
            return;
        }

        CalculateFanLayout(numberOfCards);
    }

    private void CalculateHorizontalLayout(int numberOfCards)
    {
        float currentWidth = cardSpacing * (numberOfCards - 1);
        float totalWidth = Mathf.Min(currentWidth, maxWidth);
        float currentSpacing = numberOfCards > 1 ? totalWidth / (numberOfCards - 1) : 0f;
        float startX = centerPoint.x - totalWidth / 2f;

        for (int i = 0; i < numberOfCards; i++)
        {
            float xPos = startX + i * currentSpacing;
            Vector3 position = new(xPos, centerPoint.y, centerPoint.z);
            cardPositions.Add(position);
            cardRotations.Add(Quaternion.identity);
        }
    }

    private void CalculateFanLayout(int numberOfCards)
    {
        if (numberOfCards == 1)
        {
            cardPositions.Add(centerPoint);
            cardRotations.Add(Quaternion.identity);
            return;
        }

        float totalWidth = Mathf.Min(cardSpacing * (numberOfCards - 1), fanWidth);
        float spacing = totalWidth / (numberOfCards - 1);
        float startX = centerPoint.x - totalWidth / 2f;

        for (int i = 0; i < numberOfCards; i++)
        {
            float xPos = startX + i * spacing;
            float normalized = totalWidth <= 0f ? 0f : (xPos - centerPoint.x) / (totalWidth / 2f);
            float yOffset = -(normalized * normalized) * fanArcHeight;
            float zAngle = -normalized * maxFanAngle;

            Vector3 position = new(xPos, centerPoint.y + yOffset, centerPoint.z);
            Quaternion rotation = Quaternion.Euler(0f, 0f, zAngle);

            cardPositions.Add(position);
            cardRotations.Add(rotation);
        }
    }
}
