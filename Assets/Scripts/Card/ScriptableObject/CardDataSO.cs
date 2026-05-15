using System.Collections.Generic;
using UnityEngine;
 
[CreateAssetMenu(fileName = "CardDataSO", menuName = "CardDataSO")]
public class CardDataSO : ScriptableObject
{
   public string CardName;

  public int CardCost;

  public CardType CardType;

  public CardEffectType CardEffectType;

  public int EffectValue;

  public Sprite CardImage;

  [TextArea]
   public string CardDescription;

   //to do:这些属性实际效果
   public List<CardEffect> CardEffects;

   [Header("Upgrade")]
   public CardDataSO upgradedCard;
   public bool CanUpgrade => upgradedCard != null;
}
