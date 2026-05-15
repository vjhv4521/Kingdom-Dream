using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CardLibrarySO", menuName = "CardLibrarySO")]
public class CardLibrarySO : ScriptableObject
{
    public List<CardLibraryEntry> CardLibraryList;
}

[System.Serializable]
public struct CardLibraryEntry
{
  
    public CardDataSO cardData;

    public int CardCount;
}