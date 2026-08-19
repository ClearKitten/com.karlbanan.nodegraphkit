using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public class PortConnectionController
    {
        private readonly GraphEditorContext context;
        private readonly Func<NodeGraphAsset> getGraph;

        public PortConnectionController(GraphEditorContext context, Func<NodeGraphAsset> getGraph)
        {
            this.context = context;
            this.getGraph = getGraph;
        }

        public bool TryStartDrag(Event e, Vector2 mouse)
        {
            if (!TryGetPortAt(mouse, out NodeAsset node, out PortDefinition port)) return false;

            context.IsConnecting = true;
            context.ConnectionSourceNode = node;
            context.ConnectionSourcePort = port;

            e.Use();
            return true;
        }

        public void FinishDrag(Vector2 mouse)
        {
            context.IsConnecting = false;

            NodeAsset sourceNode = context.ConnectionSourceNode;
            PortDefinition sourcePort = context.ConnectionSourcePort;

            context.ConnectionSourceNode = null;
            context.ConnectionSourcePort = default;

            if (sourceNode == null) return;
            if (!TryGetPortAt(mouse, out NodeAsset targetNode, out PortDefinition targetPort)) return;
            if (targetNode == sourceNode) return;

            NodeAsset outputNode;
            NodeAsset inputNode;
            PortDefinition outputPort;
            PortDefinition inputPort;

            if (sourcePort.Direction == PortDirection.Output && targetPort.Direction == PortDirection.Input)
            {
                outputNode = sourceNode;
                outputPort = sourcePort;
                inputNode = targetNode;
                inputPort = targetPort;
            }
            else if (sourcePort.Direction == PortDirection.Input && targetPort.Direction == PortDirection.Output)
            {
                outputNode = targetNode; 
                outputPort = targetPort;
                inputNode = sourceNode; 
                inputPort = sourcePort;
            }
            else return; 

            if (outputPort.DataType != inputPort.DataType) return;

            CreateConnection(outputNode, outputPort, inputNode, inputPort);
        }

        private void CreateConnection(NodeAsset outputNode, PortDefinition outputPort, NodeAsset inputNode, PortDefinition inputPort)
        {
            if (outputPort.MaxConnections == 0 || inputPort.MaxConnections == 0) return;

            foreach(PortEdge existing in outputNode.PortEdges)
            {
                if (existing.FromPortId == outputPort.Id && existing.ToNode == inputNode && existing.ToPortId == inputPort.Id) return; 
            }

            Undo.RecordObject(outputNode, "Create Connection");
            Undo.RecordObject(inputNode, "Create Connection");

            EnforceCapacity(outputNode, outputPort);
            EnforceCapacity(inputNode, inputPort);

            outputNode.AddPortEdge(outputPort.Id, inputNode, inputPort.Id);

            EditorUtility.SetDirty(outputNode);
            EditorUtility.SetDirty(inputNode);
        }

        private void EnforceCapacity(NodeAsset node, PortDefinition port)
        {
            if (port.MaxConnections < 0) return;

            List<(NodeAsset OwnerNode, PortEdge Edge)> existing = GetConnectionsForPort(node, port);

            while(existing.Count >= port.MaxConnections && existing.Count > 0)
            {
                (NodeAsset ownerNode, PortEdge edge) = existing[0];

                Undo.RecordObject(ownerNode, "Replace Connection");
                ownerNode.RemovePortEdge(edge);
                EditorUtility.SetDirty(ownerNode);

                existing.RemoveAt(0);
            }
        }

        private List<(NodeAsset OwnerNode, PortEdge Edge)> GetConnectionsForPort(NodeAsset node, PortDefinition port)
        {
            List<(NodeAsset, PortEdge)> result = new();
            NodeGraphAsset graph = getGraph();

            if(port.Direction == PortDirection.Output)
            {
                foreach(PortEdge edge in node.PortEdges)
                {
                    if(edge.FromPortId == port.Id) result.Add((node, edge));
                }
            }
            else if(graph != null)
            {
                foreach(NodeAsset candidate in graph.NodeList)
                {
                    foreach(PortEdge edge in candidate.PortEdges)
                    {
                        if (edge.ToNode == node && edge.ToPortId == port.Id) result.Add((candidate, edge));
                    }
                }
            }
            return result;
        }

        public bool TryStartSelection(Event e, Vector2 mouse, bool eligable)
        {
            if (!eligable || !TryGetClickedConnection(mouse, out NodeAsset owner, out PortEdge edge)) return false;

            context.SelectedNodes.Clear();
            context.SelectedConnectionOwner = owner;
            context.SelectedConnectionEdge = edge;
            e.Use();
            return true;
        }

        public bool DeleteSelected()
        {
            if (context.SelectedConnectionOwner == null || context.SelectedConnectionEdge == null) return false;

            Undo.RecordObject(context.SelectedConnectionOwner, "Delete Connection");
            context.SelectedConnectionOwner.RemovePortEdge(context.SelectedConnectionEdge);
            EditorUtility.SetDirty(context.SelectedConnectionOwner);

            context.SelectedConnectionOwner = null;
            context.SelectedConnectionEdge = null;
            return true;
        }

        public void DrawConnections()
        {
            NodeGraphAsset graph = getGraph();
            if (graph == null) return;

            Handles.BeginGUI();

            foreach (NodeAsset owner in graph.NodeList)
            {
                if (owner.PortEdges.Count == 0) continue;
                if (!context.TryGetNodeView(owner, out GenericNodeView ownerView)) continue;

                NodeDrawer ownerDrawer = NodeDrawerRegistry.GetDrawer(owner.GetType());

                foreach (PortEdge edge in owner.PortEdges)
                {
                    if (!TryGetPortPosition(owner, ownerView.Rect, edge.FromPortId, out Vector2 outputPos)) continue;
                    if (!context.TryGetNodeView(edge.ToNode, out GenericNodeView targetView)) continue;
                    if (!TryGetPortPosition(edge.ToNode, targetView.Rect, edge.ToPortId, out Vector2 inputPos)) continue;

                    Color color = PortColorRegistry.GetColor(GetPortDataType(owner, edge.FromPortId));
                    bool isSelected = context.SelectedConnectionOwner == owner && context.SelectedConnectionEdge == edge;

                    ownerDrawer.DrawConnection(outputPos, inputPos, color, context.Zoom, isSelected);
                }
            }

            if (context.IsConnecting && context.ConnectionSourceNode != null && context.TryGetNodeView(context.ConnectionSourceNode, out GenericNodeView sourceView))
            {
                if (TryGetPortPosition(context.ConnectionSourceNode, sourceView.Rect, context.ConnectionSourcePort.Id, out Vector2 previewStart))
                {
                    NodeDrawer previewDrawer = NodeDrawerRegistry.GetDrawer(context.ConnectionSourceNode.GetType());
                    Color previewColor = PortColorRegistry.GetColor(context.ConnectionSourcePort.DataType);

                    previewDrawer.DrawConnection(previewStart, Event.current.mousePosition, previewColor, context.Zoom);
                }
            }

            Handles.EndGUI();
        }

        public void DrawPorts()
        {
            foreach (GenericNodeView view in context.NodeViews)
            {
                NodeDrawer drawer = NodeDrawerRegistry.GetDrawer(view.Node.GetType());

                foreach ((PortDefinition port, Vector2 position) in GetNodePorts(view.Node, view.Rect))
                {
                    Color color = PortColorRegistry.GetColor(port.DataType);
                    drawer.DrawPort(position, color, context.Zoom, port.Direction);
                    DrawPortLabel(port, position, context.Zoom);
                }
            }
        }

        private static void DrawPortLabel(PortDefinition port, Vector2 position, float zoom)
        {
            if (string.IsNullOrEmpty(port.Label)) return;

            Vector2 size = GraphStyles.MutedLabelStyle.CalcSize(new GUIContent(port.Label)) * zoom;
            float padding = 6f * zoom;

            Rect labelRect = port.Direction == PortDirection.Output
                ? new(position.x - size.x - padding, position.y - size.y * 0.5f, size.x, size.y)
                : new(position.x + padding, position.y - size.y * 0.5f, size.x, size.y);

            GraphUtility.DrawScaledLabel(labelRect, port.Label, GraphStyles.MutedLabelStyle, zoom);
        }

        private bool TryGetClickedConnection(Vector2 mousePos, out NodeAsset outOwner, out PortEdge outEdge)
        {
            outOwner = null;
            outEdge = null;
            float minDistance = 15f;

            NodeGraphAsset graph = getGraph();
            if (graph == null) return false;

            foreach(NodeAsset owner in graph.NodeList)
            {
                if (owner.PortEdges.Count == 0) continue;
                if (!context.TryGetNodeView(owner, out GenericNodeView ownerView)) continue;

                NodeDrawer ownerDrawer = NodeDrawerRegistry.GetDrawer(owner.GetType());

                foreach(PortEdge edge in owner.PortEdges)
                {
                    if (!TryGetPortPosition(owner, ownerView.Rect, edge.FromPortId, out Vector2 outputPos)) continue;
                    if (!context.TryGetNodeView(edge.ToNode, out GenericNodeView targetView)) continue;
                    if (!TryGetPortPosition(edge.ToNode, targetView.Rect, edge.ToPortId, out Vector2 inputPos)) continue;

                    float dist = ownerDrawer.GetDistanceToConnection(mousePos, outputPos, inputPos);
                    if (dist < minDistance)
                    {
                        minDistance = dist;
                        outOwner = owner;
                        outEdge = edge;
                    }
                }
            }

            return outEdge != null;
        }

        private bool TryGetPortAt(Vector2 point, out NodeAsset node, out PortDefinition port)
        {
            for(int i = context.NodeViews.Count - 1; i >= 0; i--)
            {
                GenericNodeView view = context.NodeViews[i];
                NodeDrawer drawer = NodeDrawerRegistry.GetDrawer(view.Node.GetType());
                float hitRadius = drawer.GetPortHitRadius(context.Zoom);

                foreach ((PortDefinition candidatePort, Vector2 position) in GetNodePorts(view.Node, view.Rect))
                {
                    if(Vector2.Distance(point, position) <= hitRadius)
                    {
                        node = view.Node;
                        port = candidatePort;
                        return true;
                    }
                }
            }

            node = null;
            port = default;
            return false;
        }

        private bool TryGetPortPosition(NodeAsset node, Rect rect, string portId, out Vector2 position)
        {
            foreach((PortDefinition port, Vector2 pos) in GetNodePorts(node, rect))
            {
                if(port.Id == portId)
                {
                    position = pos;
                    return true;
                }
            }

            position = default;
            return false;
        }

        private static IEnumerable<(PortDefinition Port, Vector2 Position)> GetNodePorts(NodeAsset node, Rect rect)
        {
            NodeDrawer drawer = NodeDrawerRegistry.GetDrawer(node.GetType());

            List<PortDefinition> inputs = new();
            List<PortDefinition> outputs = new();

            foreach(PortDefinition port in node.GetPortDefinitions())
            {
                if (port.Direction == PortDirection.Input) inputs.Add(port);
                else outputs.Add(port);
            }

            for(int i = 0; i < inputs.Count; i++)
            {
                yield return (inputs[i], drawer.GetPortPosition(node, rect, inputs[i], i, inputs.Count));
            }

            for(int i = 0; i < outputs.Count; i++)
            {
                yield return (outputs[i], drawer.GetPortPosition(node, rect, outputs[i], i, outputs.Count));
            }
        }

        private static Type GetPortDataType(NodeAsset node, string portId)
        {
            foreach(PortDefinition port in node.GetPortDefinitions())
            {
                if (port.Id == portId) return port.DataType;
            }
            return null;
        }
    }
}
