using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public static class NodeGraphAssetUtility
    {
        public static void DeleteNode(NodeGraphAsset graph, NodeAsset node)
        {
            if (graph == null || node == null) return;

            Undo.RecordObject(graph, "Delete Node");

            foreach (NodeAsset n in graph.NodeList)
            {
                Undo.RecordObject(n, "Delete Node");

                if (node is GroupNodeAsset group && n.ParentGroup == group)
                {
                    n.ClearParentGroup();
                }
            }

            graph.RemoveNode(node);

            Undo.DestroyObjectImmediate(node);

            EditorUtility.SetDirty(graph);
        }
    }
}
