using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public static class NodeGraphClipboard
    {
        private class ClipboardEntry
        {
            public Type NodeType;
            public string Json;
            public Vector2 OriginalPosition;
        }

        private static readonly List<ClipboardEntry> entries = new();
        private static readonly List<(int from, string fromPort, int to, string toPort)> internalPortEdges = new();
        private static readonly List<(int member, int group)> internalGroupMemberships = new();

        public static bool HasContent => entries.Count > 0;

        public static void Copy(IEnumerable<NodeAsset> nodes)
        {
            List<NodeAsset> nodeList = new(nodes);
            Dictionary<NodeAsset, int> indexLookup = new();

            entries.Clear();
            internalPortEdges.Clear();
            internalGroupMemberships.Clear();

            for (int i = 0; i < nodeList.Count; i++) indexLookup[nodeList[i]] = i;

            foreach (NodeAsset node in nodeList)
            {
                entries.Add(new()
                {
                    NodeType = node.GetType(),
                    Json = EditorJsonUtility.ToJson(node),
                    OriginalPosition = node.EditorPosition
                });
            }

            for (int i = 0; i < nodeList.Count; i++)
            {
                foreach (PortEdge edge in nodeList[i].PortEdges)
                {
                    if (indexLookup.TryGetValue(edge.ToNode, out int targetIndex))
                    {
                        internalPortEdges.Add((i, edge.FromPortId, targetIndex, edge.ToPortId));
                    }
                }

                if (nodeList[i].ParentGroup != null && indexLookup.TryGetValue(nodeList[i].ParentGroup, out int groupIndex))
                {
                    internalGroupMemberships.Add((i, groupIndex));
                }
            }
        }

        public static List<NodeAsset> PasteAtPosition(NodeGraphAsset graph, Vector2 pasteCenter)
        {
            Vector2 originalCenter = GetCenter();
            return CreateFromEntries(graph, entry => entry.OriginalPosition - originalCenter + pasteCenter);
        }

        public static List<NodeAsset> PasteWithOffset(NodeGraphAsset graph, Vector2 offset)
        {
            return CreateFromEntries(graph, entry => entry.OriginalPosition + offset);
        }

        private static List<NodeAsset> CreateFromEntries(NodeGraphAsset graph, Func<ClipboardEntry, Vector2> positionSelector)
        {
            List<NodeAsset> pasted = new();
            if (!HasContent || graph == null) return pasted;

            Undo.RecordObject(graph, "Paste Nodes");

            foreach (ClipboardEntry entry in entries)
            {
                NodeAsset node = (NodeAsset)ScriptableObject.CreateInstance(entry.NodeType);
                EditorJsonUtility.FromJsonOverwrite(entry.Json, node);

                node.name = entry.NodeType.Name;
                node.ClearGuid();
                node.EnsureGuid();
                node.ClearPortEdges();
                node.EditorPosition = positionSelector(entry);

                pasted.Add(node);
            }

            foreach ((int fromIndex, string fromPortId, int toIndex, string toPortId) in internalPortEdges)
            {
                pasted[fromIndex].AddPortEdge(fromPortId, pasted[toIndex], toPortId);
            }

            foreach ((int memberIndex, int groupIndex) in internalGroupMemberships)
            {
                if (pasted[groupIndex] is GroupNodeAsset group) pasted[memberIndex].SetParentGroup(group);
            }

            foreach (NodeAsset node in pasted)
            {
                graph.AddNode(node);
                AssetDatabase.AddObjectToAsset(node, graph);
                Undo.RegisterCreatedObjectUndo(node, "Paste Node");
            }

            EditorUtility.SetDirty(graph);

            return pasted;
        }

        private static Vector2 GetCenter()
        {
            if (entries.Count == 0) return Vector2.zero;

            Vector2 sum = Vector2.zero;
            foreach (ClipboardEntry entry in entries) sum += entry.OriginalPosition;
            return sum / entries.Count;
        }
    }
}
