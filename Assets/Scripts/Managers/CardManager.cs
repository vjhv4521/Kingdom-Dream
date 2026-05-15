using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class CardManager : MonoBehaviour
{
   public PoolTool poolTool;

   public List<CardDataSO> cardDataList;//存储游戏中可能出现的卡牌

   [Header("卡牌库")]

   public CardLibrarySO NewGameCardLibrary;

   public CardLibrarySO currentCardLibrary;

   private void InitializeCardDataList()//初始化卡牌数据列表
   {
       Addressables.LoadAssetsAsync<CardDataSO>("CardData", null).Completed += OnCardDataLoaded;
    }
 
   private void Awake()
    {
        InitializeCardDataList();
        foreach (var entry in NewGameCardLibrary.CardLibraryList)//将新游戏卡牌库中的卡牌添加到当前卡牌库中,但因为在awake中调用，所以一次游戏只会调用一次 若想开始二周目则需要改善代码
        {
            currentCardLibrary.CardLibraryList.Add(entry);
        }
    }

    private void OnDisable()
    {
        currentCardLibrary.CardLibraryList.Clear();
    }
    private void OnCardDataLoaded(AsyncOperationHandle<IList<CardDataSO>> handle) // ✅ 参数不变
{
    if (handle.Status == AsyncOperationStatus.Succeeded)
    {
        cardDataList = new List<CardDataSO>(handle.Result); // ✅ IList 转 List
    }
    else
    {
        Debug.LogError("加载卡牌数据失败");
    }
}

//提供外部接口获取和回收卡牌

public GameObject GetCard()//获取卡牌
{
    var cardObj = poolTool.GetObjectFromPool();
    cardObj.transform.localScale = Vector3.zero;
    return cardObj;
}
public void ReturnCard(GameObject card)//回收卡牌
{
    poolTool.ReleaseObjectToPool(card);
}

}
