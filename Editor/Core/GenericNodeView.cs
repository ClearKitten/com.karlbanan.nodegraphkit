using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public class GenericNodeView
    {
        public NodeAsset Node { get; }
        public Rect Rect;

        public GenericNodeView(NodeAsset node, Vector2 panOffset, float zoom)
        {
            Node = node;
            Rect = new(node.EditorPosition * zoom + panOffset, node.EditorSize * zoom);
        }

        public void UpdateScreenPosition(Vector2 panOffset, float zoom)
        {
            Rect.position = Node.EditorPosition * zoom + panOffset;
            Rect.size = Node.EditorSize * zoom;
        }
    }
}
