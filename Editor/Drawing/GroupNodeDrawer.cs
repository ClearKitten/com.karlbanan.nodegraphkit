using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    [NodeDrawer(typeof(GroupNodeAsset))]
    public class GroupNodeDrawer : NodeDrawer
    {
        private const float TITLE_HEIGHT = 26f;
        private const float RESIZE_HANDLE_SIZE = 14f;

        protected override void DrawBody(NodeAsset node, Rect rect, bool hovered, bool selected, float zoom)
        {
            Color fill = node.GetAccentColor();
            fill.a = 0.15f;
            EditorGUI.DrawRect(rect, fill);

            Rect titleBar = new(rect.x, rect.y, rect.width, TITLE_HEIGHT * zoom);
            Color titleColor = node.GetAccentColor();
            titleColor.a = 0.75f;
            EditorGUI.DrawRect(titleBar, titleColor);

            GraphUtility.DrawOutline(rect, node.GetAccentColor(), Mathf.Max(1f, 1.5f * zoom));

            if (TryGetResizeHandleRect(rect, zoom, out Rect handleRect))
            {
                EditorGUI.DrawRect(handleRect, new(1f, 1f, 1f, 0.25f));
                EditorGUIUtility.AddCursorRect(handleRect, MouseCursor.ResizeUpLeft);
            }
        }

        protected override void DrawContent(NodeAsset node, Rect rect, float zoom)
        {
           
        }

        public override Rect GetTitleRect(NodeAsset node, Rect rect, float zoom)
        {
            return new(rect.x + 8f * zoom, rect.y, rect.width - 16f * zoom, TITLE_HEIGHT * zoom);
        }

        protected override void DrawSelectionOutline(NodeAsset node, Rect rect, float zoom)
        {
            GraphUtility.DrawOutline(rect, GraphStyles.SelectedAccent, Mathf.Max(2f, 2.5f * zoom));
        }

        public override bool TryGetResizeHandleRect(Rect nodeRect, float zoom, out Rect handleRect)
        {
            float size = RESIZE_HANDLE_SIZE * Mathf.Max(0.6f, zoom);
            handleRect = new(nodeRect.xMax - size, nodeRect.yMax - size, size, size);
            return true;
        }
    }
}
