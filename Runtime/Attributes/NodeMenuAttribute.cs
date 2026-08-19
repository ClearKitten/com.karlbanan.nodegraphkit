using System;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    [AttributeUsage(AttributeTargets.Class)]
    public class NodeMenuAttribute : Attribute
    {
        public readonly string MenuName;
        public readonly Type[] GraphAssetTypes;

        public NodeMenuAttribute(string menuName, params Type[] graphAssetTypes)
        {
            MenuName = menuName;
            GraphAssetTypes = graphAssetTypes;
        }
    }
}
