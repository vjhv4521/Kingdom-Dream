using UnityEngine;
using UnityEngine.Events;

public class BaseEventSO<T> : ScriptableObject//用泛型来定义事件的参数类型
{
    [TextArea]
   public string description;

   public UnityAction<T> OnEventRaised;

   public string lastSender;


public void RaiseEvent(T value,object sender)
{
    OnEventRaised?.Invoke(value);
    lastSender = sender.ToString();
}
}