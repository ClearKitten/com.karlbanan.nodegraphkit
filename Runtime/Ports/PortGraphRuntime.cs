using System.Collections.Generic;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public static class PortGraphRuntime
    {
        public static object EvaluatePort(NodeGraphAsset graph, NodeAsset node, string portId)
        {
            return EvaluatePort(graph, node, portId, new());
        }

        public static object EvaluatePort(NodeGraphAsset graph, NodeAsset node, string portId, HashSet<(NodeAsset, string)> visited)
        {
            if (graph == null || node == null || string.IsNullOrEmpty(portId)) return null;
            if (!visited.Add((node, portId))) return null; 

            PortDefinition? definition = FindPortDefinition(node, portId);
            if (definition == null) return null;

            if (definition.Value.Direction == PortDirection.Output)
            {
                return node.Evaluate(portId, inputPortId => EvaluatePort(graph, node, inputPortId, visited));
            }

            if (TryFindIncomingEdge(graph, node, portId, out NodeAsset sourceNode, out string sourcePortId))
            {
                return EvaluatePort(graph, sourceNode, sourcePortId, visited);
            }

            return null;
        }

        public static bool TryFindIncomingEdge(NodeGraphAsset graph, NodeAsset targetNode, string targetPortId, out NodeAsset sourceNode, out string sourcePortId)
        {
            foreach (NodeAsset candidate in graph.NodeList)
            {
                foreach (PortEdge edge in candidate.PortEdges)
                {
                    if (edge.ToNode == targetNode && edge.ToPortId == targetPortId)
                    {
                        sourceNode = candidate;
                        sourcePortId = edge.FromPortId;
                        return true;
                    }
                }
            }

            sourceNode = null;
            sourcePortId = null;
            return false;
        }

        public static PortDefinition? FindPortDefinition(NodeAsset node, string portId)
        {
            foreach (PortDefinition port in node.GetPortDefinitions())
            {
                if (port.Id == portId) return port;
            }

            return null;
        }
    }
}
