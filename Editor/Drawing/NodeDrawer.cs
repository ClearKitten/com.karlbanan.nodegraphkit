using UnityEngine;
using System.Collections.Generic;
using UnityEditor;

namespace KarlBanan.NodeGraphKit
{
    public class NodeDrawer 
    {
        private const float CORNER_RADIUS = 10f;

        protected virtual Color NodeBackgroundColor => new(0.16f, 0.16f, 0.16f, 0.95f);

        protected virtual Color NodeBackgroundHoverColor => new(0.22f, 0.22f, 0.22f, 0.95f);

        protected virtual Color SelectedConnectionColor => GraphStyles.SelectedAccent;

        protected virtual GUIStyle TitleTextStyle => GraphStyles.NodeTitleStyle;

        protected virtual GUIStyle PreviewTextStyle => GraphStyles.NodePreviewStyle;

        public virtual void Draw(NodeAsset node, Rect rect, bool hovered, bool selected, float zoom, bool isRenaming = false)
        {
            DrawBody(node, rect, hovered, selected, zoom);
            DrawContent(node, rect, zoom);

            if (!isRenaming) DrawTitleLabel(node, rect, zoom);

            if (selected) DrawSelectionOutline(node, rect, zoom);
        }

        protected virtual void DrawBody(NodeAsset node, Rect rect, bool hovered, bool selected, float zoom)
        {
            float radius = CORNER_RADIUS * zoom;
            Color bodyColor = hovered ? NodeBackgroundHoverColor : NodeBackgroundColor;

            GraphUtility.DrawRoundedRect(rect, radius, bodyColor);
        }

        protected virtual void DrawContent(NodeAsset node, Rect rect, float zoom)
        {
            Rect content = GraphUtility.AddPadding(rect, 8f * zoom);
            float topOffset = 6f * zoom;

            Rect titleRect = new(content.x, content.y + topOffset, content.width, 18f * zoom);

            string preview = node.GetPreviewText();
            if (!string.IsNullOrEmpty(preview) && content.height > 30f * zoom)
            {
                Rect previewRect = new(content.x, titleRect.yMax + 2f * zoom, content.width, content.height - titleRect.height - topOffset);

                GraphUtility.DrawScaledLabel(previewRect, preview, PreviewTextStyle, zoom);
            }
        }

        protected virtual void DrawTitleLabel(NodeAsset node, Rect rect, float zoom)
        {
            Rect titleRect = GetTitleRect(node, rect, zoom);
            GraphUtility.DrawScaledLabel(titleRect, node.DisplayName, TitleTextStyle, zoom);
        }

        public virtual Rect GetTitleRect(NodeAsset node, Rect rect, float zoom)
        {
            Rect content = GraphUtility.AddPadding(rect, 8f * zoom);
            float topOffset = 6f * zoom;
            return new(content.x, content.y + topOffset, content.width, 18f * zoom);
        }

        protected virtual void DrawSelectionOutline(NodeAsset node, Rect rect, float zoom)
        {
            float radius = CORNER_RADIUS * zoom;
            float thickness = Mathf.Max(2f, 3.5f * zoom);

            GraphUtility.DrawRoundedRectOutline(rect, radius, node.GetAccentColor(), thickness);
        }

        public virtual void DrawResizeHandle(Rect screenRect, float zoom)
        {
            if (!TryGetResizeHandleRect(screenRect, zoom, out Rect handleRect)) return;

            EditorGUI.DrawRect(handleRect, new(1f, 1f, 1f, 0.25f));
            EditorGUIUtility.AddCursorRect(handleRect, MouseCursor.ResizeUpLeft);
        }

        public virtual bool TryGetResizeHandleRect(Rect nodeRect, float zoom, out Rect handleRect)
        {
            handleRect = default;
            return false;
        }

        public virtual Vector2 GetPortPosition(NodeAsset node, Rect rect, PortDefinition port, int indexInDirection, int countInDirection)
        {
            float t = countInDirection <= 1 ? 0.5f : (indexInDirection + 1f) / (countInDirection + 1f);
            float y = rect.y + rect.height * t;

            return port.Direction == PortDirection.Output ? new(rect.xMax, y) : new(rect.xMin, y);
        }

        public virtual float GetPortHitRadius(float zoom) => Mathf.Max(6f, 8f * zoom);

        public virtual void DrawPort(Vector2 position, Color color, float zoom, PortDirection direction)
        {
            float outerRadius = Mathf.Max(4f, 6f * zoom);
            float innerRadius = outerRadius * 0.5f;

            Handles.color = new(0.1f, 0.1f, 0.1f, 1f);
            Handles.DrawSolidDisc(position, Vector3.forward, outerRadius + 1.5f * zoom);

            Handles.color = color;
            Handles.DrawSolidDisc(position, Vector3.forward, outerRadius);

            Handles.color = direction == PortDirection.Output ? Color.white : new(0.15f, 0.15f, 0.15f, 1f);
            Handles.DrawSolidDisc(position, Vector3.forward, innerRadius);

            Handles.color = Color.white;
        }

        public virtual float GetDistanceToConnection(Vector2 point, Vector2 start, Vector2 end)
        {
            float tangent = Mathf.Max(60f, Mathf.Abs(end.x - start.x) * 0.45f);
            Vector2 startTangent = start + Vector2.right * tangent;
            Vector2 endTangent = end + Vector2.left * tangent;

            return HandleUtility.DistancePointBezier(point, start, end, startTangent, endTangent);
        }

        public virtual void DrawConnection(Vector2 start, Vector2 end, Color color, float zoom, bool isSelected = false)
        {
            float tangent = Mathf.Max(60f, Mathf.Abs(end.x - start.x) * 0.45f);
            Vector2 startTangent = start + Vector2.right * tangent;
            Vector2 endTangent = end + Vector2.left * tangent;

            float thickness = isSelected ? Mathf.Max(4f, 6f * zoom) : 3f;
            Color drawColor = isSelected ? SelectedConnectionColor : color;

            Handles.DrawBezier(start, end, startTangent, endTangent, drawColor, null, thickness);

            Vector2 arrowDirection = GetLineDirection(endTangent, end);
            DrawArrowHead(end, arrowDirection, drawColor, Mathf.Max(8f, 12f * zoom), Mathf.Max(5f, 7f * zoom));
        }

        protected static Vector2 GetLineDirection(Vector2 from, Vector2 to)
        {
            Vector2 direction = to - from;
            if (direction.sqrMagnitude < 0.001f) return Vector2.right; 
            return direction.normalized;
        }

        protected static void DrawArrowHead(Vector2 position, Vector2 direction, Color color, float length, float width)
        {
            if (direction == Vector2.zero) return;

            Vector2 normal = new(-direction.y, direction.x);

            Vector2 tip = position;
            Vector2 left = position - direction * length + normal * width;
            Vector2 right = position - direction * length - normal * width;

            Handles.color = color;
            Handles.DrawAAConvexPolygon(tip, left, right);
            Handles.color = Color.white;
        }
    }
}
