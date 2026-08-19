using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public static class NodePanelRegistry
    {
        private static readonly NodePanel defaultPanel = new();
        private static Dictionary<Type, NodePanel> cache;

        public static NodePanel GetPanel(Type nodeAssetType)
        {
            cache ??= BuildCache();

            for (Type type = nodeAssetType; type != null && type != typeof(NodeAsset); type = type.BaseType)
            {
                if (cache.TryGetValue(type, out NodePanel panel)) return panel;
            }

            return defaultPanel;
        }

        private static Dictionary<Type, NodePanel> BuildCache()
        {
            Dictionary<Type, NodePanel> result = new();

            foreach (Type panelType in TypeCache.GetTypesDerivedFrom<NodePanel>())
            {
                NodePanelAttribute attribute = panelType.GetCustomAttribute<NodePanelAttribute>();
                if (attribute?.NodeAssetType == null) continue;
                if (Activator.CreateInstance(panelType) is not NodePanel panel) continue;

                result[attribute.NodeAssetType] = panel;
            }

            return result;
        }
    }
}
