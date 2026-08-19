using System;

namespace KarlBanan.NodeGraphKit
{
    [AttributeUsage(AttributeTargets.Class)]
    public class NodeDrawerAttribute : Attribute
    {
        public readonly Type NodeAssetType;

        public NodeDrawerAttribute(Type nodeAssetType)
        {
            NodeAssetType = nodeAssetType;
        }
    }
}
