using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public class NodeSelectionController
    {
        private readonly GraphEditorContext context;
        private readonly Func<NodeGraphAsset> getGraph;

        public NodeSelectionController(GraphEditorContext context, Func<NodeGraphAsset> getGraph)
        {
            this.context = context;
            this.getGraph = getGraph;
        }

        public bool TryStartGroupResize(Event e, Vector2 mouse)
        {
            if (!TryGetGroupResizeHandle(mouse, out NodeAsset groupToResize)) return false;

            Undo.RecordObject(groupToResize, "Resize Group");

            context.ResizingNode = groupToResize;
            context.ResizeStartMouse = mouse;
            context.ResizeStartSize = groupToResize.EditorSize;

            e.Use();
            return true;
        }

        public void HandleGroupResizeDrag(Event e, Vector2 mouse)
        {
            Vector2 delta = (mouse - context.ResizeStartMouse) / context.Zoom;
            Vector2 newSize = context.ResizeStartSize + delta;

            Vector2 minSize = GetMinimumGroupSize(context.ResizingNode);
            newSize.x = Mathf.Max(minSize.x, newSize.x);
            newSize.y = Mathf.Max(minSize.y, newSize.y);

            context.ResizingNode.EditorSize = newSize;

            context.RefreshScreenPositions();
            e.Use();
        }

        public void FinishGroupResize()
        {
            if (context.ResizingNode == null) return;

            EditorUtility.SetDirty(context.ResizingNode);
            context.ResizingNode = null;
        }

        public void StartNodeSelectionAndDrag(Event e, Vector2 mouse, GenericNodeView clicked)
        {
            context.SelectedConnectionOwner = null;
            context.SelectedConnectionEdge = null;

            bool additive = e.shift || e.control || e.command;

            if (!context.SelectedNodes.Contains(clicked.Node))
            {
                if (!additive) context.SelectedNodes.Clear();

                context.SelectedNodes.Add(clicked.Node);
                if (clicked.Node is GroupNodeAsset) context.SelectedNodes.UnionWith(GetGroupMembers(clicked.Node));
            }
            else if (additive)
            {
                context.SelectedNodes.Remove(clicked.Node);
                if (clicked.Node is GroupNodeAsset)
                {
                    foreach (NodeAsset member in GetGroupMembers(clicked.Node)) context.SelectedNodes.Remove(member);
                }
            }
            else
            {
                if (clicked.Node is not GroupNodeAsset && clicked.Node.ParentGroup != null && context.SelectedNodes.Contains(clicked.Node.ParentGroup))
                {
                    context.SelectedNodes.Clear();
                    context.SelectedNodes.Add(clicked.Node);
                }
            }

            Selection.activeObject = clicked.Node;

            context.IsDraggingNodes = true;
            context.DragStartMouse = mouse;
            context.DragStartPositions.Clear();

            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName("Move Node");

            foreach (NodeAsset node in context.SelectedNodes)
            {
                Undo.RecordObject(node, "Move Node");
                context.DragStartPositions[node] = node.EditorPosition;
            }
        }

        public void StartBoxSelection(Event e, Vector2 mouse)
        {
            context.SelectedConnectionOwner = null;
            context.SelectedConnectionEdge = null;

            bool additive = e.shift || e.control || e.command;

            context.IsBoxSelecting = true;
            context.BoxSelectStart = mouse;
            context.BoxSelectEnd = mouse;

            context.BoxSelectBaseNodes.Clear();

            if (additive) context.BoxSelectBaseNodes.UnionWith(context.SelectedNodes);
            else context.SelectedNodes.Clear();
        }

        public void HandleDrag(Event e, Vector2 mouse)
        {
            Vector2 delta = (mouse - context.DragStartMouse) / context.Zoom;
            bool snap = context.GridSnapEnabled != e.control;

            foreach (KeyValuePair<NodeAsset, Vector2> kvp in context.DragStartPositions)
            {
                Vector2 newPosition = kvp.Value + delta;
                if (snap) newPosition = NodeGeometryUtility.SnapToGrid(newPosition, context.GridSnapSize);

                GroupNodeAsset parentGroup = kvp.Key.ParentGroup;

                if (parentGroup != null && !context.DragStartPositions.ContainsKey(parentGroup))
                {
                    newPosition = NodeGeometryUtility.ClampToGroupBounds(newPosition, kvp.Key.EditorSize, parentGroup);
                }

                kvp.Key.EditorPosition = newPosition;
            }

            context.RefreshScreenPositions();
            e.Use();
        }

        public void FinishDrag()
        {
            context.IsDraggingNodes = false;

            foreach (NodeAsset node in context.DragStartPositions.Keys)
            {
                if (node.ParentGroup == null && node is not GroupNodeAsset)
                {
                    GroupNodeAsset newParent = FindGroupContaining(node);

                    if (newParent != null)
                    {
                        Undo.RecordObject(node, "Move Node");
                        node.SetParentGroup(newParent);
                    }
                }

                EditorUtility.SetDirty(node);
            }
        }

        public void UpdateBoxSelection()
        {
            Rect box = context.SelectionBoxRect;

            context.SelectedNodes.Clear();
            context.SelectedNodes.UnionWith(context.BoxSelectBaseNodes);

            foreach (GenericNodeView view in context.NodeViews)
            {
                if (!box.Overlaps(view.Rect)) continue;

                context.SelectedNodes.Add(view.Node);
                if (view.Node is GroupNodeAsset) context.SelectedNodes.UnionWith(GetGroupMembers(view.Node));
            }
        }

        public void FinalizeBoxSelection()
        {
            context.IsBoxSelecting = false;
            ApplyUnitySelection(context.SelectedNodes);
        }

        public void SelectNodes(List<NodeAsset> nodes)
        {
            context.SelectedNodes.Clear();
            context.SelectedNodes.UnionWith(nodes);
            context.SelectedConnectionOwner = null;
            context.SelectedConnectionEdge = null;

            ApplyUnitySelection(nodes);
        }

        private static void ApplyUnitySelection(IReadOnlyCollection<NodeAsset> nodes)
        {
            if (nodes.Count == 0)
            {
                Selection.objects = new UnityEngine.Object[0];
                return;
            }

            UnityEngine.Object[] selectedObjects = new UnityEngine.Object[nodes.Count];
            int index = 0;
            foreach (NodeAsset node in nodes) selectedObjects[index++] = node;

            Selection.objects = selectedObjects;
        }

        public IEnumerable<NodeAsset> ExpandSelectionWithGroupContents(IEnumerable<NodeAsset> selection)
        {
            HashSet<NodeAsset> expanded = new(selection);

            foreach (NodeAsset node in selection)
            {
                if (node is GroupNodeAsset group)
                {
                    foreach (NodeAsset member in GetGroupMembers(group)) expanded.Add(member);
                }
            }

            return expanded;
        }

        public void CreateGroupFromSelection(NodeGraphAsset graph)
        {
            List<NodeAsset> members = new();

            foreach (NodeAsset node in context.SelectedNodes)
            {
                if (node is GroupNodeAsset) continue; 
                members.Add(node);
            }

            if (members.Count == 0) return;

            Rect bounds = NodeGeometryUtility.GetSelectionBounds(context.SelectedNodes);
            const float padding = 40f;

            GroupNodeAsset group = (GroupNodeAsset)ScriptableObject.CreateInstance(typeof(GroupNodeAsset));
            group.name = nameof(GroupNodeAsset);
            group.EnsureGuid();
            group.DisplayName = "New Group";
            group.EditorPosition = new(bounds.x - padding, bounds.y - padding);
            group.EditorSize = new(bounds.width + padding * 2f, bounds.height + padding * 2f);

            Undo.RecordObject(graph, "Create Group");

            graph.AddNode(group);
            AssetDatabase.AddObjectToAsset(group, graph);

            Undo.RegisterCreatedObjectUndo(group, "Create Group");

            foreach (NodeAsset member in members)
            {
                Undo.RecordObject(member, "Create Group");
                member.SetParentGroup(group);
                EditorUtility.SetDirty(member);
            }

            EditorUtility.SetDirty(graph);
        }

        public IEnumerable<NodeAsset> GetGroupMembers(NodeAsset group)
        {
            NodeGraphAsset graph = getGraph();
            if (group == null || graph == null) yield break;

            foreach (NodeAsset node in graph.NodeList)
            {
                if (node == null || node == group) continue;
                if (node.ParentGroup == group) yield return node;
            }
        }

        private Vector2 GetMinimumGroupSize(NodeAsset group)
        {
            const float minWidth = 60f;
            const float minHeight = 60f;
            const float padding = 8f;

            float requiredWidth = minWidth;
            float requiredHeight = minHeight;

            foreach (NodeAsset member in GetGroupMembers(group))
            {
                float memberRight = (member.EditorPosition.x - group.EditorPosition.x) + member.EditorSize.x + padding;
                float memberBottom = (member.EditorPosition.y - group.EditorPosition.y) + member.EditorSize.y + padding;

                requiredWidth = Mathf.Max(requiredWidth, memberRight);
                requiredHeight = Mathf.Max(requiredHeight, memberBottom);
            }

            return new(requiredWidth, requiredHeight);
        }

        private GroupNodeAsset FindGroupContaining(NodeAsset node)
        {
            NodeGraphAsset graph = getGraph();
            if (graph == null) return null;

            Rect nodeBounds = new(node.EditorPosition, node.EditorSize);

            foreach (NodeAsset candidate in graph.NodeList)
            {
                if (candidate is not GroupNodeAsset group) continue;

                Rect groupBounds = new(group.EditorPosition, group.EditorSize);

                if (groupBounds.Contains(nodeBounds.min) && groupBounds.Contains(nodeBounds.max))
                {
                    return group;
                }
            }

            return null;
        }

        private bool TryGetGroupResizeHandle(Vector2 point, out NodeAsset node)
        {
            for (int i = context.NodeViews.Count - 1; i >= 0; i--)
            {
                GenericNodeView view = context.NodeViews[i];
                NodeDrawer drawer = NodeDrawerRegistry.GetDrawer(view.Node.GetType());

                if (drawer.TryGetResizeHandleRect(view.Rect, context.Zoom, out Rect handle) && handle.Contains(point))
                {
                    node = view.Node;
                    return true;
                }
            }

            node = null;
            return false;
        }
    }
}
