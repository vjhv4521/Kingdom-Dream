using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu( fileName = "RoomData", menuName = "Room/RoomDataSO")]//房间数据脚本ableObject
public class RoomDataSO : ScriptableObject
{
    public Sprite roomIcon;//房间图标
    public RoomType roomType;//房间类型
    public AssetReference roomScene;//房间场景
}