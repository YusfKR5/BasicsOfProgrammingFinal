using System;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(WeaponData))]
public class WeaponDataInspector : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();   // normal Inspector'ý çiz

        if (GUILayout.Button("AddComponent"))
            ShowMenu();
    }

    void ShowMenu()
    {
        var weapon = (WeaponData)target;   // þu an seçili asset
        var menu = new GenericMenu();      // açýlýr menü

        // ComponentData'dan türeyen her class için bir satýr
        foreach (Type type in TypeCache.GetTypesDerivedFrom<ComponentData>())
        {
            if (type.IsAbstract) continue;

            menu.AddItem(new GUIContent(type.Name), false, () =>
            {
                Undo.RecordObject(weapon, "Component Ekle");   // Ctrl+Z çalýþsýn
                weapon.componentDatas.Add((ComponentData)Activator.CreateInstance(type));
                EditorUtility.SetDirty(weapon);                // deðiþiklik kaydedilsin
            });
        }

        menu.ShowAsContext();
    }
}