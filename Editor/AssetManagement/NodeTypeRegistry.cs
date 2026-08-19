using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public static class NodeTypeRegistry
    {
        public static IEnumerable<(Type NodeType, string MenuName)> GetCreatableNodeTypes(Type graphAssetType)
        {
            foreach (Type type in TypeCache.GetTypesDerivedFrom<NodeAsset>())
            {
                if (type.IsAbstract) continue;

                NodeMenuAttribute attribute = type.GetCustomAttribute<NodeMenuAttribute>();
                if (attribute == null) continue;

                bool appliesToAllGraphs = attribute.GraphAssetTypes == null || attribute.GraphAssetTypes.Length == 0;

                if (!appliesToAllGraphs && Array.IndexOf(attribute.GraphAssetTypes, graphAssetType) < 0) continue;

                yield return (type, attribute.MenuName);
            }
        }
    }
}
