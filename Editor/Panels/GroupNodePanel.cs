using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    [NodePanel(typeof(GroupNodeAsset))]
    public class GroupNodePanel : NodePanel
    {
        protected override void DrawFields(SerializedObject serializedObject)
        {
            base.DrawFields(serializedObject);

            SerializedProperty groupDescriptionProp = serializedObject.FindProperty("groupDescription");
            if (groupDescriptionProp != null) EditorGUILayout.PropertyField(groupDescriptionProp);
        }
    }
}
