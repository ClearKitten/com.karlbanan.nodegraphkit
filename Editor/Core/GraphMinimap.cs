using System;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public class GraphMinimap
    {
        private const float WIDTH = 180f;
        private const float HEIGHT = 140f;
        private const float MARGIN = 12f;
        private const float PADDING = 60f;

        private readonly GraphEditorContext context;
        private readonly Func<NodeGraphAsset> getGraph;

        public GraphMinimap(GraphEditorContext context, Func<NodeGraphAsset> getGraph)
        {
            this.context = context;
            this.getGraph = getGraph;
        }

        public bool HandleInput(Event e, Vector2 mouse, Rect windowRect)
        {
            NodeGraphAsset graph = getGraph();
            if (graph == null || graph.NodeList.Count == 0) return false;
            if (e.type != EventType.MouseDown && e.type != EventType.MouseDrag) return false;
            if (e.button != 0) return false;

            Rect minimapRect = GetRect(windowRect);
            if (!minimapRect.Contains(mouse)) return false;

            Rect worldBounds = GetPaddedWorldBounds(graph);
            float scale = GetScale(minimapRect, worldBounds);
            Vector2 centerOffset = GetCenterOffset(minimapRect, worldBounds, scale);

            Vector2 worldPos = worldBounds.position + (mouse - centerOffset) / scale;

            context.PanOffset = new Vector2(windowRect.width, windowRect.height) * 0.5f - worldPos * context.Zoom;
            context.RefreshScreenPositions();

            e.Use();
            return true;
        }

        public void Draw(Rect windowRect)
        {
            NodeGraphAsset graph = getGraph();
            if (graph == null || graph.NodeList.Count == 0) return;

            Rect minimapRect = GetRect(windowRect);

            EditorGUI.DrawRect(minimapRect, new(0f, 0f, 0f, 0.55f));
            GraphUtility.DrawOutline(minimapRect, GraphStyles.NodeBorder, 1f);

            Rect worldBounds = GetPaddedWorldBounds(graph);
            float scale = GetScale(minimapRect, worldBounds);
            Vector2 centerOffset = GetCenterOffset(minimapRect, worldBounds, scale);

            foreach (NodeAsset node in graph.NodeList)
            {
                if (node is GroupNodeAsset)
                {
                    Vector2 topLeft = centerOffset + (node.EditorPosition - worldBounds.position) * scale;
                    Vector2 size = Vector2.Max(node.EditorSize * scale, Vector2.one);

                    EditorGUI.DrawRect(new(topLeft, size), node.GetAccentColor());
                }
            }

            foreach (NodeAsset node in graph.NodeList)
            {
                if (node is not GroupNodeAsset)
                {
                    Vector2 topLeft = centerOffset + (node.EditorPosition - worldBounds.position) * scale;
                    Vector2 size = Vector2.Max(node.EditorSize * scale, Vector2.one);

                    EditorGUI.DrawRect(new(topLeft, size), node.GetAccentColor());
                }
            }

            Vector2 viewMin = centerOffset + ((Vector2.zero - context.PanOffset) / context.Zoom - worldBounds.position) * scale;
            Vector2 viewMax = centerOffset + ((new Vector2(windowRect.width, windowRect.height) - context.PanOffset) / context.Zoom - worldBounds.position) * scale;

            Rect viewportRect = Rect.MinMaxRect(
                Mathf.Clamp(viewMin.x, minimapRect.xMin, minimapRect.xMax),
                Mathf.Clamp(viewMin.y, minimapRect.yMin, minimapRect.yMax),
                Mathf.Clamp(viewMax.x, minimapRect.xMin, minimapRect.xMax),
                Mathf.Clamp(viewMax.y, minimapRect.yMin, minimapRect.yMax)
            );

            if (viewportRect.width > 0f && viewportRect.height > 0f)
            {
                GraphUtility.DrawOutline(viewportRect, Color.white, 1.5f);
            }
        }

        private Rect GetRect(Rect windowRect) => new(
            windowRect.width - WIDTH - MARGIN,
            windowRect.height - HEIGHT - MARGIN,
            WIDTH,
            HEIGHT);

        private static Rect GetPaddedWorldBounds(NodeGraphAsset graph)
        {
            Rect bounds = NodeGeometryUtility.GetSelectionBounds(graph.NodeList);

            return new(
                bounds.x - PADDING,
                bounds.y - PADDING,
                bounds.width + PADDING * 2f,
                bounds.height + PADDING * 2f
            );
        }

        private static float GetScale(Rect minimapRect, Rect worldBounds)
        {
            return Mathf.Min(minimapRect.width / worldBounds.width, minimapRect.height / worldBounds.height);
        }

        private static Vector2 GetCenterOffset(Rect minimapRect, Rect worldBounds, float scale)
        {
            Vector2 contentSize = worldBounds.size * scale;
            return minimapRect.position + (minimapRect.size - contentSize) * 0.5f;
        }
    }
}
