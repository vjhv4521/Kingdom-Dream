using UnityEngine;
using UnityEngine.Pool;
public class PoolTool : MonoBehaviour
{
   public GameObject objPrefab;

   public ObjectPool<GameObject> pool;

   private void Awake()
   {
    //初始化对象池
      pool = new ObjectPool<GameObject>(
        createFunc: () => Instantiate(objPrefab, transform),
        actionOnGet: (obj) => obj.SetActive(true),
        actionOnRelease: (obj) => obj.SetActive(false),
        actionOnDestroy: (obj) => Destroy(obj),
        defaultCapacity: 10,
        maxSize: 100
      );

    //预填充对象池
    PreFillPool(10);
    
   }

   private void PreFillPool(int count)
    {
        var preFillPoll = new GameObject[count];
        for (int i = 0; i < count; i++)
        {
            preFillPoll[i] = pool.Get();
        }

        foreach (var item in preFillPoll)
        {
            pool.Release(item);
        }
    }

    public GameObject GetObjectFromPool()
    {
        return pool.Get();
    }

    public void ReleaseObjectToPool(GameObject obj)
    {
        pool.Release(obj);
    }
}
