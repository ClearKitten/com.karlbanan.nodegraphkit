using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public class NodeGraphEditorWindow<TGraph> : EditorWindow, INodeGraphEditorWindow where TGraph : NodeGraphAsset
    {
        [SerializeField] protected TGraph GraphAsset;
        protected readonly GraphEditorContext Context = new();

        private NodeSelectionController selectionController;
        private PortConnectionController portController;
        private NodeRenameController renameController;
        private GraphMinimap minimap;
        private NodeDataPanelDrawer panel;

        protected virtual Color WindowBackgroundColor => GraphStyles.WindowBackground;

        protected virtual Color GridColor => new(1f, 1f, 1f, 0.05f);

        protected virtual Color PanelBackgroundColor => GraphStyles.PanelBackground;

        protected virtual Color PanelBorderColor => GraphStyles.NodeBorder;

        protected virtual Color PanelBorderActiveColor => GraphStyles.SelectedAccent;

        protected virtual Color SelectionBoxColor => GraphStyles.SelectedAccent;

        protected virtual void OnEnable()
        {
            selectionController = new(Context, () => GraphAsset);
            portController = new(Context, () => GraphAsset);
            renameController = new(Context);
            minimap = new(Context, () => GraphAsset);
            panel = new(Context);

            Undo.undoRedoPerformed += OnUndoRedo;

            if (GraphAsset != null)
            {
                Context.GraphAsset = GraphAsset;
                RefreshNodeViews();
            }
        }

        protected virtual void OnDisable()
        {
            Undo.undoRedoPerformed -= OnUndoRedo;
        }

        private void OnUndoRedo()
        {
            if (GraphAsset != null)
            {
                RefreshNodeViews();
                Repaint();
            }
        }

        public void LoadGraph(NodeGraphAsset graphAsset)
        {
            if (graphAsset is not TGraph typed) return;

            GraphAsset = typed;
            Context.GraphAsset = typed;
            RefreshNodeViews();
            Repaint();
        }

        protected void RefreshNodeViews()
        {
            Context.NodeViews.Clear();
            if (GraphAsset == null) return;

            foreach (NodeAsset node in GraphAsset.NodeList)
            {
                node.EnsureGuid();
                Context.NodeViews.Add(new(node, Context.PanOffset, Context.Zoom));
            }
        }

        protected virtual void OnGUI()
        {
            if (GraphAsset == null)
            {
                EditorGUILayout.HelpBox("No graph asset loaded. Double click a graph asset to open it here.", MessageType.Info);
                return;
            }

            GraphStyles.Initialize();

            panel.BackgroundColor = PanelBackgroundColor;
            panel.BorderColor = PanelBorderColor;
            panel.BorderActiveColor = PanelBorderActiveColor;

            Rect viewPort = new(0f, 0f, position.width, position.height);

            GraphUtility.DrawWindowBackground(position, WindowBackgroundColor);
            GraphUtility.DrawGrid(viewPort, Context.PanOffset, Context.Zoom, Context.GridSnapSize, GridColor);

            HandleInput();

            portController.DrawConnections();
            DrawNodes();
            DrawSelectionBox();
            panel.Draw(position);
            minimap.Draw(position);

            GUILayout.BeginArea(new(position.width - 190f, 8f, 260f, 18f));
            GUILayout.Label($"{GraphAsset.name}    *    {Context.NodeViews.Count} nodes", GraphStyles.SubTitleStyle);
            GUILayout.EndArea();

            if (GUI.changed) Repaint();
        }

        private void HandleInput()
        {
            Event e = Event.current;
            Vector2 mouse = e.mousePosition;

            if (panel.HandleResizeInput(e, mouse, position)) { Repaint(); return; }
            if (minimap.HandleInput(e, mouse, position)) { Repaint(); return; }

            renameController.HandleKeys(e);
            renameController.HandleShortcutKey(e);

            bool overPanel = mouse.x <= panel.Width;
            bool isRenaming = Context.RenamingNode != null;

            if (!isRenaming)
            {
                HandleZoom(e, mouse, overPanel);
                HandlePanning(e, mouse, overPanel);
                HandleCreateNodeMenuShortcut(e, mouse, overPanel);
            }

            HandleCanvasMouseInput(e, mouse, overPanel);

            if (!isRenaming)
            {
                HandleClipboardShortcuts(e, mouse);
                HandleDeleteShortcut(e);
            }

            if (Context.IsConnecting || Context.IsBoxSelecting) Repaint();
        }

        private void HandleZoom(Event e, Vector2 mouse, bool overPanel)
        {
            if (e.type != EventType.ScrollWheel || overPanel) return;

            float oldZoom = Context.Zoom;
            Context.Zoom = Mathf.Clamp(Context.Zoom - e.delta.y * 0.04f, GraphEditorContext.MIN_ZOOM, GraphEditorContext.MAX_ZOOM);

            Vector2 graphMouse = (mouse - Context.PanOffset) / oldZoom;
            Context.PanOffset = mouse - graphMouse * Context.Zoom;

            Context.RefreshScreenPositions();
            e.Use();
        }

        private void HandlePanning(Event e, Vector2 mouse, bool overPanel)
        {
            if (e.type == EventType.MouseDown && e.button == 2 && !overPanel)
            {
                Context.IsPanning = true;
                Context.PanStartMouse = mouse;
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && Context.IsPanning)
            {
                Context.PanOffset += e.delta;
                Context.RefreshScreenPositions();
                e.Use();
            }
            else if (e.type == EventType.MouseUp && e.button == 2)
            {
                Context.IsPanning = false;
                e.Use();
            }
        }

        private void HandleCreateNodeMenuShortcut(Event e, Vector2 mouse, bool overPanel)
        {
            if (e.type != EventType.MouseDown || e.button != 1 || overPanel) return;

            ShowCreateNodeMenu((mouse - Context.PanOffset) / Context.Zoom);
            e.Use();
        }

        private void HandleCanvasMouseInput(Event e, Vector2 mouse, bool overPanel)
        {
            if (e.type == EventType.MouseDown && e.button == 0 && !overPanel)
            {
                HandleCanvasMouseDown(e, mouse);
            }
            else if (e.type == EventType.MouseDrag && Context.ResizingNode != null)
            {
                selectionController.HandleGroupResizeDrag(e, mouse);
            }
            else if (e.type == EventType.MouseDrag && Context.IsDraggingNodes)
            {
                selectionController.HandleDrag(e, mouse);
            }
            else if (e.type == EventType.MouseDrag && Context.IsBoxSelecting)
            {
                Context.BoxSelectEnd = mouse;
                selectionController.UpdateBoxSelection();
                e.Use();
            }
            else if (e.type == EventType.MouseUp && e.button == 0)
            {
                HandleCanvasMouseUp(mouse);
            }
        }

        private void HandleCanvasMouseDown(Event e, Vector2 mouse)
        {
            if (Context.RenamingNode != null)
            {
                if (renameController.ClickIsInsideActiveField(mouse)) return;
                renameController.Commit();
            }

            if (selectionController.TryStartGroupResize(e, mouse)) return;
            if (portController.TryStartDrag(e, mouse)) return;

            GenericNodeView clicked = Context.GetNodeViewAt(mouse);

            if (renameController.TryStart(e, mouse, clicked)) return;

            bool connectionSelectionEligible = clicked == null || clicked.Node is GroupNodeAsset;
            if (portController.TryStartSelection(e, mouse, connectionSelectionEligible)) return;

            if (clicked != null) selectionController.StartNodeSelectionAndDrag(e, mouse, clicked);
            else selectionController.StartBoxSelection(e, mouse);

            e.Use();
        }

        private void HandleCanvasMouseUp(Vector2 mouse)
        {
            bool handled = false;

            if (Context.ResizingNode != null)
            {
                selectionController.FinishGroupResize();
                handled = true;
            }

            if (Context.IsDraggingNodes)
            {
                selectionController.FinishDrag();
                handled = true;
            }

            if (Context.IsBoxSelecting)
            {
                selectionController.FinalizeBoxSelection();
                handled = true;
            }

            if (Context.IsConnecting)
            {
                portController.FinishDrag(mouse);
                handled = true;
            }

            if (handled) Event.current.Use();
        }

        private void HandleClipboardShortcuts(Event e, Vector2 mouse)
        {
            if (e.type != EventType.KeyDown || !(e.control || e.command)) return;

            if (e.keyCode == KeyCode.C)
            {
                if (Context.SelectedNodes.Count > 0) NodeGraphClipboard.Copy(selectionController.ExpandSelectionWithGroupContents(Context.SelectedNodes));
                e.Use();
            }
            else if (e.keyCode == KeyCode.V)
            {
                if (NodeGraphClipboard.HasContent)
                {
                    Vector2 pasteCenter = (mouse - Context.PanOffset) / Context.Zoom;
                    Undo.IncrementCurrentGroup();
                    Undo.SetCurrentGroupName("Paste Nodes");

                    List<NodeAsset> pasted = NodeGraphClipboard.PasteAtPosition(GraphAsset, pasteCenter);

                    RefreshNodeViews();
                    selectionController.SelectNodes(pasted);
                }
                e.Use();
            }
            else if (e.keyCode == KeyCode.D)
            {
                if (Context.SelectedNodes.Count > 0)
                {
                    NodeGraphClipboard.Copy(selectionController.ExpandSelectionWithGroupContents(Context.SelectedNodes));

                    Undo.IncrementCurrentGroup();
                    Undo.SetCurrentGroupName("Duplicate Nodes");

                    List<NodeAsset> duplicated = NodeGraphClipboard.PasteWithOffset(GraphAsset, new(30f, 30f));

                    RefreshNodeViews();
                    selectionController.SelectNodes(duplicated);
                }
                e.Use();
            }
        }

        private void HandleDeleteShortcut(Event e)
        {
            if (e.type != EventType.KeyDown || e.keyCode != KeyCode.Delete) return;

            if (portController.DeleteSelected())
            {
                e.Use();
            }
            else if (Context.SelectedNodes.Count > 0)
            {
                Undo.IncrementCurrentGroup();

                foreach (NodeAsset node in new List<NodeAsset>(Context.SelectedNodes))
                {
                    NodeGraphAssetUtility.DeleteNode(GraphAsset, node);
                }

                Context.SelectedNodes.Clear();
                RefreshNodeViews();
                e.Use();
            }
        }

        private void ShowCreateNodeMenu(Vector2 graphPosition)
        {
            List<NodeCreationMenu.Entry> entries = new();

            if (Context.SelectedNodes.Count > 0)
            {
                entries.Add(new("Create Group From Selection", () =>
                {
                    selectionController.CreateGroupFromSelection(GraphAsset);
                    RefreshNodeViews();
                }));
            }

            List<(Type NodeType, string MenuName)> creatableTypes = new(NodeTypeRegistry.GetCreatableNodeTypes(typeof(TGraph)));
            creatableTypes.Sort((a, b) => string.CompareOrdinal(a.MenuName, b.MenuName));

            foreach ((Type nodeType, string menuName) in creatableTypes)
            {
                entries.Add(new(menuName, () => CreateNode(nodeType, graphPosition)));
            }

            if (entries.Count == 0) return;

            PopupWindow.Show(new(Event.current.mousePosition, Vector2.zero), new NodeCreationMenu(entries));
        }

        private void CreateNode(Type nodeType, Vector2 graphPosition)
        {
            NodeAsset node = (NodeAsset)CreateInstance(nodeType);
            node.name = nodeType.Name;
            node.EnsureGuid();
            node.DisplayName = ObjectNames.NicifyVariableName(nodeType.Name);
            node.EditorSize = node.DefaultEditorSize;
            node.EditorPosition = Context.GridSnapEnabled ? NodeGeometryUtility.SnapToGrid(graphPosition, Context.GridSnapSize) : graphPosition;

            Undo.RecordObject(GraphAsset, "Create Node");

            GraphAsset.AddNode(node);

            AssetDatabase.AddObjectToAsset(node, GraphAsset);

            Undo.RegisterCreatedObjectUndo(node, "Create Node");

            EditorUtility.SetDirty(GraphAsset);

            RefreshNodeViews();
        }

        private void DrawNodes()
        {
            Handles.BeginGUI();

            foreach (GenericNodeView view in Context.NodeViews)
            {
                if (view.Node is GroupNodeAsset && !Context.SelectedNodes.Contains(view.Node)) DrawSingleNode(view);
            }

            foreach (GenericNodeView view in Context.NodeViews)
            {
                if (view.Node is not GroupNodeAsset && !Context.SelectedNodes.Contains(view.Node)) DrawSingleNode(view);
            }

            foreach (GenericNodeView view in Context.NodeViews)
            {
                if (view.Node is GroupNodeAsset && Context.SelectedNodes.Contains(view.Node)) DrawSingleNode(view);
            }

            foreach (GenericNodeView view in Context.NodeViews)
            {
                if (view.Node is not GroupNodeAsset && Context.SelectedNodes.Contains(view.Node)) DrawSingleNode(view);
            }

            portController.DrawPorts();
            renameController.DrawActiveField();

            Handles.EndGUI();
        }

        private void DrawSingleNode(GenericNodeView view)
        {
            bool selected = Context.SelectedNodes.Contains(view.Node);
            bool hovered = view.Rect.Contains(Event.current.mousePosition);
            bool isRenaming = Context.RenamingNode == view.Node;

            NodeDrawer drawer = NodeDrawerRegistry.GetDrawer(view.Node.GetType());
            drawer.Draw(view.Node, view.Rect, hovered, selected, Context.Zoom, isRenaming);
        }

        private void DrawSelectionBox()
        {
            if (!Context.IsBoxSelecting) return;
            GraphUtility.DrawSelectionRect(Context.SelectionBoxRect, SelectionBoxColor);
        }
    }
}
