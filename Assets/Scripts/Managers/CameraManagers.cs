using UnityEngine;
// 新建一个 CameraManager.cs 挂在 Main Camera 上
public class CameraManager : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}