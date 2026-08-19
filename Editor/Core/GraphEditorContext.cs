using System.Collections.Generic;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public class GraphEditorContext
    {
        public NodeGraphAsset GraphAsset;
        public Vector2 PanOffset;
        public float Zoom = 1f;
        public readonly Vector2 NodeSize = new(160f, 80f);

        public readonly List<GenericNodeView> NodeViews = new();
        public readonly HashSet<NodeAsset> SelectedNodes = new();

        public bool IsPanning;
        public Vector2 PanStartMouse;

        public bool IsDraggingNodes;
        public Vector2 DragStartMouse;
        public readonly Dictionary<NodeAsset, Vector2> DragStartPositions = new();

        public bool IsConnecting;
        public NodeAsset ConnectionSourceNode;
        public PortDefinition ConnectionSourcePort;

        public bool IsBoxSelecting;
        public Vector2 BoxSelectStart;
        public Vector2 BoxSelectEnd;

        public readonly HashSet<NodeAsset> BoxSelectBaseNodes = new();

        public NodeAsset SelectedConnectionOwner;
        public PortEdge SelectedConnectionEdge;

        public NodeAsset RenamingNode;

        public bool GridSnapEnabled;
        public float GridSnapSize = 20f;

        public NodeAsset ResizingNode;
        public Vector2 ResizeStartMouse;
        public Vector2 ResizeStartSize;

        public Rect SelectionBoxRect => Rect.MinMaxRect(
            Mathf.Min(BoxSelectStart.x, BoxSelectEnd.x),
            Mathf.Min(BoxSelectStart.y, BoxSelectEnd.y),
            Mathf.Max(BoxSelectStart.x, BoxSelectEnd.x),
            Mathf.Max(BoxSelectStart.y, BoxSelectEnd.y)
        );

        public const float MIN_ZOOM = 0.35f;
        public const float MAX_ZOOM = 2f;

        public GenericNodeView GetNodeViewAt(Vector2 point)
        {
            GenericNodeView groupMatch = null; 

            for(int i = NodeViews.Count - 1; i >= 0; i--)
            {
                GenericNodeView view = NodeViews[i];
                if (!view.Rect.Contains(point)) continue;

                if(view.Node is GroupNodeAsset)
                {
                    groupMatch ??= view;
                    continue;
                }

                return view;
            }

            return groupMatch;
        }

        public bool TryGetNodeView(NodeAsset node, out GenericNodeView view)
        {
            foreach(GenericNodeView v in NodeViews)
            {
                if(v.Node == node)
                {
                    view = v;
                    return true;
                }
            }
            view = null;
            return false;
        }

        public void RefreshScreenPositions()
        {
            foreach(GenericNodeView view in NodeViews)
            {
                view.UpdateScreenPosition(PanOffset, Zoom);
            }
        }
    }
}
