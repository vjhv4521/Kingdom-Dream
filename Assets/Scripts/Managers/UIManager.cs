using UnityEngine;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    private RestRoomUIController restRoomUI;
    private TreasureRoomUIController treasureRoomUI;

    private void Start()
    {
        BindRoomDocuments();
    }

    private void Update()
    {
        if (restRoomUI == null || treasureRoomUI == null)
        {
            BindRoomDocuments();
        }
    }

    private void BindRoomDocuments()
    {
        UIDocument[] documents = FindObjectsByType<UIDocument>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (UIDocument document in documents)
        {
            if (document == null || document.rootVisualElement == null)
            {
                continue;
            }

            if (restRoomUI == null && document.rootVisualElement.Q<VisualElement>("RestRoomPanel") != null)
            {
                restRoomUI = document.GetComponent<RestRoomUIController>();
                if (restRoomUI == null)
                {
                    restRoomUI = document.gameObject.AddComponent<RestRoomUIController>();
                }
            }

            if (treasureRoomUI == null && document.rootVisualElement.Q<VisualElement>("TreasurePanel") != null)
            {
                treasureRoomUI = document.GetComponent<TreasureRoomUIController>();
                if (treasureRoomUI == null)
                {
                    treasureRoomUI = document.gameObject.AddComponent<TreasureRoomUIController>();
                }
            }
        }
    }
}
