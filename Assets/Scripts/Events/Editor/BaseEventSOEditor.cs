using UnityEngine;
using UnityEditor;
using System.Collections.Generic;


public class BaseEventSOEditor<T> : Editor
{
    private BaseEventSO<T> baseEventSO;

    private void OnEnable()
    {
        if(baseEventSO == null)
        baseEventSO = target as BaseEventSO<T>;
    }
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        EditorGUILayout.LabelField("Registered Listeners:"+ GetListeners().Count);

        foreach(var listener in GetListeners())
        {
            EditorGUILayout.LabelField("Listener: " + listener.ToString());
        }
    }

    private List<MonoBehaviour> GetListeners()
    {
        List<MonoBehaviour> listeners = new List<MonoBehaviour>();

        if(baseEventSO.OnEventRaised == null)
            return listeners;
        var subscribers = baseEventSO.OnEventRaised.GetInvocationList();

        foreach (var subscriber in subscribers)
        {
           var obj = subscriber.Target as MonoBehaviour;
           if(!listeners.Contains(obj))
           {
               listeners.Add(obj);
           }
        }
        return listeners;
    }
}
