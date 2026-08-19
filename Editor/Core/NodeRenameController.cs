using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public class NodeRenameController
    {
        private readonly GraphEditorContext context;
        private bool fieldFocused;
        private string originalValue = "";

        public NodeRenameController(GraphEditorContext context)
        {
            this.context = context;
        }

        public bool TryStart(Event e, Vector2 mouse, GenericNodeView clicked)
        {
            if (clicked == null || e.clickCount != 2) return false;

            NodeDrawer drawer = NodeDrawerRegistry.GetDrawer(clicked.Node.GetType());
            Rect titleRect = drawer.GetTitleRect(clicked.Node, clicked.Rect, context.Zoom);

            if (!titleRect.Contains(mouse)) return false;

            Begin(clicked.Node);
            e.Use();
            return true;
        }

        public void HandleShortcutKey(Event e)
        {
            if (e.type != EventType.KeyDown || e.keyCode != KeyCode.F2) return;
            if (context.SelectedNodes.Count != 1) return;

            foreach (NodeAsset node in context.SelectedNodes)
            {
                Begin(node);
                break;
            }

            e.Use();
        }

        public void HandleKeys(Event e)
        {
            if (context.RenamingNode == null || e.type != EventType.KeyDown) return;

            if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
            {
                Commit();
                e.Use();
            }
            else if (e.keyCode == KeyCode.Escape)
            {
                Cancel();
                e.Use();
            }
        }

        private void Begin(NodeAsset node)
        {
            context.RenamingNode = node;
            originalValue = node.DisplayName;
            fieldFocused = false;
        }

        public bool ClickIsInsideActiveField(Vector2 mouse)
        {
            if (context.RenamingNode == null) return false;
            if (!context.TryGetNodeView(context.RenamingNode, out GenericNodeView view)) return false;

            NodeDrawer drawer = NodeDrawerRegistry.GetDrawer(context.RenamingNode.GetType());
            Rect titleRect = drawer.GetTitleRect(context.RenamingNode, view.Rect, context.Zoom);

            return titleRect.Contains(mouse);
        }

        public void Commit()
        {
            if (context.RenamingNode == null) return;

            string trimmed = context.RenamingNode.DisplayName?.Trim();

            context.RenamingNode.DisplayName = string.IsNullOrEmpty(trimmed) ? originalValue : trimmed;
            EditorUtility.SetDirty(context.RenamingNode);

            context.RenamingNode = null;
            GUI.FocusControl(null);
        }

        public void Cancel()
        {
            if(context.RenamingNode != null)
            {
                context.RenamingNode.DisplayName = originalValue;
                EditorUtility.SetDirty(context.RenamingNode);
            }

            context.RenamingNode = null;
            GUI.FocusControl(null);
        }

        public void DrawActiveField()
        {
            if (context.RenamingNode == null) return;
            if (!context.TryGetNodeView(context.RenamingNode, out GenericNodeView view)) return;

            NodeDrawer drawer = NodeDrawerRegistry.GetDrawer(context.RenamingNode.GetType());
            Rect titleRect = drawer.GetTitleRect(context.RenamingNode, view.Rect, context.Zoom);

            SerializedObject serializedObject = new(context.RenamingNode);
            SerializedProperty displayNameProperty = serializedObject.FindProperty("displayName");

            GUI.SetNextControlName("NodeRenameField");

            EditorGUI.BeginChangeCheck();
            string newValue = GraphUtility.DrawScaledTextField(titleRect, displayNameProperty.stringValue, GraphStyles.NodeTitleStyle, context.Zoom);
            if (EditorGUI.EndChangeCheck())
            {
                displayNameProperty.stringValue = newValue;
                serializedObject.ApplyModifiedProperties();
            }

            if (!fieldFocused)
            {
                EditorGUI.FocusTextInControl("NodeRenameField");
                fieldFocused = true;
            }
        }
    }
}
