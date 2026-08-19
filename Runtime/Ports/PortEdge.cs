using System;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    [Serializable]
    public class PortEdge
    {
        [SerializeField] private string fromPortId;
        [SerializeField] private NodeAsset toNode;
        [SerializeField] private string toPortId;

        public string FromPortId => fromPortId;

        public NodeAsset ToNode => toNode;

        public string ToPortId => toPortId;

        public PortEdge(string fromPortId, NodeAsset toNode, string toPortId)
        {
            this.fromPortId = fromPortId;
            this.toNode = toNode;
            this.toPortId = toPortId;
        }
    }
}
