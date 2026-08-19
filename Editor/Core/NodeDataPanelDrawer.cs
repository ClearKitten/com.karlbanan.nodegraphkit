using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public class NodeDataPanelDrawer
    {
        private const float MIN_WIDTH = 80f;
        private const float RESIZE_HANDLE_THICKNESS = 4f;

        private readonly GraphEditorContext context;
        private bool isResizing;
        private Vector2 scrollPosition;

        public float Width { get; private set; } = 260f;

        public Color BackgroundColor { get; set; }

        public Color BorderColor { get; set; }

        public Color BorderActiveColor { get; set; }

        public NodeDataPanelDrawer(GraphEditorContext context)
        {
            this.context = context;
        }

        public bool HandleResizeInput(Event e, Vector2 mouse, Rect windowRect)
        {
            Rect handleRect = GetHandleRect(windowRect.height);

            if (e.type == EventType.MouseDown && e.button == 0 && handleRect.Contains(mouse))
            {
                isResizing = true;
                e.Use();
                return true;
            }

            if (!isResizing) return false;

            if (e.type == EventType.MouseDrag)
            {
                Width = Mathf.Clamp(mouse.x, MIN_WIDTH, windowRect.width - 100f);
                e.Use();
                return true;
            }

            if (e.type == EventType.MouseUp)
            {
                isResizing = false;
                e.Use();
                return true;
            }

            return false;
        }

        public void Draw(Rect windowRect)
        {
            Rect panelRect = new(0f, 0f, Width, windowRect.height);
            Rect handleRect = GetHandleRect(windowRect.height);

            EditorGUI.DrawRect(panelRect, BackgroundColor);

            bool handleActive = isResizing || handleRect.Contains(Event.current.mousePosition);
            EditorGUI.DrawRect(new(panelRect.xMax - 1f, 0f, 1f, panelRect.height), handleActive ? BorderActiveColor : BorderColor);

            EditorGUIUtility.AddCursorRect(handleRect, MouseCursor.ResizeHorizontal);

            GUILayout.BeginArea(GraphUtility.AddPadding(panelRect, 10f));
            try
            {
                scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
                try
                {
                    if (context.SelectedNodes.Count == 0)
                    {
                        EditorGUILayout.LabelField("Select a node to edit its data.", GraphStyles.MutedLabelStyle, GUILayout.Width(Width - 28f));
                    }
                    else
                    {
                        foreach (List<NodeAsset> group in GroupSelectedNodesByPanel())
                        {
                            if (group == null || group.Count == 0 || group[0] == null) continue;

                            NodePanel panel = NodePanelRegistry.GetPanel(group[0].GetType());
                            panel?.Draw(group.ToArray());
                            EditorGUILayout.Space(10f);
                        }
                    }
                }
                finally
                {
                    EditorGUILayout.EndScrollView();
                }
            }
            finally
            {
                GUILayout.EndArea();
            }
        }

        private List<List<NodeAsset>> GroupSelectedNodesByPanel()
        {
            Dictionary<Type, List<NodeAsset>> groups = new();
            List<Type> order = new();

            foreach (NodeAsset node in context.SelectedNodes)
            {
                Type nodeType = node.GetType();

                if (!groups.TryGetValue(nodeType, out List<NodeAsset> list))
                {
                    list = new();
                    groups[nodeType] = list;
                    order.Add(nodeType);
                }

                list.Add(node);
            }

            List<List<NodeAsset>> result = new();
            foreach (Type type in order) result.Add(groups[type]);
            return result;
        }

        private Rect GetHandleRect(float windowHeight) => new(Width - RESIZE_HANDLE_THICKNESS, 0f, RESIZE_HANDLE_THICKNESS * 2f, windowHeight);
    }
}
