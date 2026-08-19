using System.Collections.Generic;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public static class NodeGeometryUtility
    {
        public static Vector2 SnapToGrid(Vector2 position, float gridSize)
        {
            if (gridSize <= 0f) return position;

            return new(
                Mathf.Round(position.x / gridSize) * gridSize,
                Mathf.Round(position.y / gridSize) * gridSize
            );
        }

        public static Rect GetSelectionBounds(IEnumerable<NodeAsset> nodes)
        {
            bool hasAny = false;
            Rect bounds = default;

            foreach(NodeAsset node in nodes)
            {
                Rect nodeBounds = new(node.EditorPosition, node.EditorSize);
                bounds = hasAny ? EncapsulateRect(bounds, nodeBounds) : nodeBounds;
                hasAny = true;
            }

            return bounds;
        }

        public static Rect EncapsulateRect(Rect a, Rect b)
        {
            return Rect.MinMaxRect(
                Mathf.Min(a.xMin, b.xMin),
                Mathf.Min(a.yMin, b.yMin),
                Mathf.Max(a.xMax, b.xMax),
                Mathf.Max(a.yMax, b.yMax)
            );
        }

        public static Vector2 ClampToGroupBounds(Vector2 position, Vector2 nodeSize, GroupNodeAsset group)
        {
            float minX = group.EditorPosition.x;
            float maxX = group.EditorPosition.x + group.EditorSize.x - nodeSize.x;
            float minY = group.EditorPosition.y;
            float maxY = group.EditorPosition.y + group.EditorSize.y - nodeSize.y;

            return new(
                Mathf.Clamp(position.x, minX, Mathf.Max(minX, maxX)),
                Mathf.Clamp(position.y, minY, Mathf.Max(minY, maxY))
            );
        }
    }
}
