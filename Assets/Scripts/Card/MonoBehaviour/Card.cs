using TMPro;
using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Rendering;

public class Card : MonoBehaviour
{
   [Header("组件")]
   public SpriteRenderer cardSprite;

   public TextMeshPro costText, typeText,descriptionText,nameText;

   public CardDataSO cardData;
   public event Action<Card> Clicked;

   [Header("原始数据")]

   public Vector3 originalPosition;

   public Quaternion originalRotation;

   public int originalLayerOrder;

   public bool isAnimating;

   private bool isHovered;

   public void Start()
   {
       Init(cardData);
   }
   public void Init(CardDataSO data)
   {
      if (data == null)
      {
         return;
      }

      cardData = data;
      cardSprite.sprite = data.CardImage;
      costText.text = data.CardCost.ToString();
      typeText.text = data.CardType.ToString();
      nameText.text = data.CardName;
      descriptionText.text = data.CardDescription;
   }

   public void UpdatePositionRatation(Vector3 position, Quaternion rotation)
   {
      originalPosition = position;
      originalRotation = rotation;
      originalLayerOrder = GetComponent<SortingGroup>().sortingOrder;
   }

   public void SetHovered(bool hovered)
   {
      if (isAnimating || isHovered == hovered)
      {
         return;
      }

      isHovered = hovered;
      transform.DOKill();

      if (hovered)
      {
         transform.position = originalPosition + Vector3.up;
         transform.rotation = Quaternion.identity;
         GetComponent<SortingGroup>().sortingOrder = 20;
         return;
      }

      transform.DOMove(originalPosition, 0.2f).SetEase(Ease.OutQuad);
      transform.DORotateQuaternion(originalRotation, 0.2f).SetEase(Ease.OutQuad);
      GetComponent<SortingGroup>().sortingOrder = originalLayerOrder;
   }

   public void SetSelectedVisual(bool selected)
   {
      isHovered = selected;
      transform.DOKill();

      SortingGroup sortingGroup = GetComponent<SortingGroup>();

      if (selected)
      {
         transform.position = originalPosition + Vector3.up;
         transform.rotation = Quaternion.identity;
         if (sortingGroup != null)
         {
            sortingGroup.sortingOrder = 20;
         }
         return;
      }

      transform.DOMove(originalPosition, 0.2f).SetEase(Ease.OutQuad);
      transform.DORotateQuaternion(originalRotation, 0.2f).SetEase(Ease.OutQuad);
      if (sortingGroup != null)
      {
         sortingGroup.sortingOrder = originalLayerOrder;
      }
   }

   public void ResetHover()
   {
      isHovered = false;
   }

   public void NotifyClicked()
   {
      if (isAnimating) return;
      Clicked?.Invoke(this);
   }

   public int GetSortingOrder()
   {
      SortingGroup sortingGroup = GetComponent<SortingGroup>();
      return sortingGroup != null ? sortingGroup.sortingOrder : originalLayerOrder;
   }
}
