using System;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    [AttributeUsage(AttributeTargets.Class)]
    public class NodeGraphEditorAttribute : Attribute
    {
        public readonly Type GraphAssetType;
        
        public NodeGraphEditorAttribute(Type graphAssetType)
        {
            GraphAssetType = graphAssetType;
        }
    }
}
