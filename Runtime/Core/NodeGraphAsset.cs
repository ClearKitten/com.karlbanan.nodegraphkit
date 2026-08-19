using System.Collections.Generic;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public abstract class NodeGraphAsset : ScriptableObject
    {
        [SerializeField] private List<NodeAsset> nodeList = new();

        public IReadOnlyList<NodeAsset> NodeList => nodeList;

        public void AddNode(NodeAsset newNode)
        {
            if (newNode != null && !nodeList.Contains(newNode)) nodeList.Add(newNode);
        }

        public void RemoveNode(NodeAsset nodeToRemove)
        {
            if (nodeToRemove == null) return;

            nodeList.Remove(nodeToRemove);

            foreach (NodeAsset node in nodeList) node.RemovePortEdgesTo(nodeToRemove);
        }
    }
}
