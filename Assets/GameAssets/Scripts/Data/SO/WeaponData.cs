using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    public List<AttackData> attackDatas;

    [SerializeReference]
    public List<ComponentData> componentDatas;

    public T GetData<T>() where T : ComponentData
    {
        foreach (var component in componentDatas)
        {
            if (component is T data)
            {
                return data;
            }
        }
        return null;
    }
}
