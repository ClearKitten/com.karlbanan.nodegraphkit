using System;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    [AttributeUsage(AttributeTargets.Class)]
    public class NodePanelAttribute : Attribute
    {
        public readonly Type NodeAssetType;

        public NodePanelAttribute(Type nodeAssetType)
        {
            NodeAssetType = nodeAssetType;
        }
    }
}
