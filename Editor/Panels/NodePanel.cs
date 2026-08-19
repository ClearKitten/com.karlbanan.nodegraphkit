using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public class NodePanel
    {
        protected virtual GUIStyle HeaderStyle => GraphStyles.TitleStyle;

        public virtual void Draw(NodeAsset[] nodes)
        {
            EditorGUILayout.LabelField(GetHeaderLabel(nodes), HeaderStyle);
            EditorGUILayout.Space(4f);

            SerializedObject serializedObject = new(nodes);
            serializedObject.Update();
            DrawFields(serializedObject);
            serializedObject.ApplyModifiedProperties();
        }

        protected virtual void DrawFields(SerializedObject serializedObject)
        {
            SerializedProperty displayNameProperty = serializedObject.FindProperty("displayName");
            if (displayNameProperty != null) EditorGUILayout.PropertyField(displayNameProperty, new GUIContent("Display Name"));
        }

        protected virtual string GetHeaderLabel(NodeAsset[] nodes)
        {
            return nodes.Length == 1
                ? nodes[0].DisplayName
                : $"{nodes.Length} nodes ({ObjectNames.NicifyVariableName(nodes[0].GetType().Name)})";
        }
    }
}
