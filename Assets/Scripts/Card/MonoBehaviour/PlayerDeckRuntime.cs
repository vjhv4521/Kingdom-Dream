using System.Collections.Generic;
using UnityEngine;

public class PlayerDeckRuntime : MonoBehaviour
{
    public CardLibrarySO startingLibrary;

    public List<CardDataSO> cards = new();

    private bool initialized;

    private void Awake()
    {
        InitializeIfNeeded();
    }

    public void InitializeIfNeeded()
    {
        if (initialized)
        {
            return;
        }

        InitializeFromLibrary();
        initialized = true;
    }

    public void InitializeFromLibrary()
    {
        cards.Clear();
        ResolveStartingLibrary();

        if (startingLibrary == null)
        {
            Debug.LogError($"{nameof(PlayerDeckRuntime)} is missing startingLibrary.", this);
            return;
        }

        foreach (CardLibraryEntry entry in startingLibrary.CardLibraryList)
        {
            if (entry.cardData == null || entry.CardCount <= 0)
            {
                continue;
            }

            for (int i = 0; i < entry.CardCount; i++)
            {
                cards.Add(entry.cardData);
            }
        }
    }

    public bool CanUpgradeCard(int index)
    {
        if (index < 0 || index >= cards.Count)
        {
            return false;
        }

        CardDataSO card = cards[index];
        return card != null && card.CanUpgrade;
    }

    public bool UpgradeCard(int index)
    {
        if (!CanUpgradeCard(index))
        {
            return false;
        }

        cards[index] = cards[index].upgradedCard;
        return true;
    }

    private void ResolveStartingLibrary()
    {
        if (startingLibrary != null)
        {
            return;
        }

        CardManager cardManager = FindFirstObjectByType<CardManager>();
        if (cardManager != null)
        {
            startingLibrary = cardManager.currentCardLibrary;
        }
    }
}
