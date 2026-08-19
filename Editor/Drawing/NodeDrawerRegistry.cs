using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public static class NodeDrawerRegistry
    {
        private static readonly NodeDrawer defaultDrawer = new();
        private static Dictionary<Type, NodeDrawer> cache;

        public static NodeDrawer GetDrawer(Type nodeAssetType)
        {
            cache ??= BuildCache();

            for (Type type = nodeAssetType; type != null && type != typeof(NodeAsset); type = type.BaseType)
            {
                if (cache.TryGetValue(type, out NodeDrawer drawer))
                {
                    return drawer;
                }
            }

            return defaultDrawer;
        }

        private static Dictionary<Type, NodeDrawer> BuildCache()
        {
            Dictionary<Type, NodeDrawer> result = new();

            foreach (Type drawerType in TypeCache.GetTypesDerivedFrom<NodeDrawer>())
            {
                NodeDrawerAttribute attribute = drawerType.GetCustomAttribute<NodeDrawerAttribute>();
                if (attribute?.NodeAssetType == null) continue;
                if (Activator.CreateInstance(drawerType) is not NodeDrawer drawer) continue;

                result[attribute.NodeAssetType] = drawer;
            }

            return result;
        }
    }
}
