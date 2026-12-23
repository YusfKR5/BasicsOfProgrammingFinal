using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(EnemyMoveControl))]
public class EnemyMoveControllerDrawer : PropertyDrawer
{
    const float ButtonHeight = 22f;

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float height = EditorGUI.GetPropertyHeight(property, label, true);
        return property.isExpanded ? height + ButtonHeight : height;   // butona yer aç
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        Rect fields = position;
        fields.height = EditorGUI.GetPropertyHeight(property, label, true);
        EditorGUI.PropertyField(fields, property, label, true);        // normal alanlar

        if (!property.isExpanded) return;

        Rect button = new Rect(position.x, fields.yMax + 2f, position.width, ButtonHeight - 2f);
        if (GUI.Button(button, "Invoke"))
        {
            foreach (Object target in property.serializedObject.targetObjects)
            {
                var control = (EnemyMoveControl)fieldInfo.GetValue(target);
                control.MoveToPosition?.Invoke();
            }
        }
    }
}