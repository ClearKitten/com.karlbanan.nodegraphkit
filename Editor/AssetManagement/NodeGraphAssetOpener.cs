using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using System;
using System.Reflection;

namespace KarlBanan.NodeGraphKit
{
    public static class NodeGraphAssetOpener
    {
        [OnOpenAsset(1)]
        public static bool OnOpenAsset(int instanceId, int line)
        {
#pragma warning disable CS0618
            if (EditorUtility.InstanceIDToObject(instanceId) is not NodeGraphAsset graphAsset) return false;
#pragma warning restore CS0618

            Type graphType = graphAsset.GetType();

            foreach (Type windowType in TypeCache.GetTypesWithAttribute<NodeGraphEditorAttribute>())
            {
                NodeGraphEditorAttribute attribute = windowType.GetCustomAttribute<NodeGraphEditorAttribute>();
                if (attribute.GraphAssetType != graphType) continue;

                EditorWindow window = EditorWindow.GetWindow(windowType, false, graphAsset.name);
                if (window is INodeGraphEditorWindow graphWindow) graphWindow.LoadGraph(graphAsset);

                return true;
            }

            return false;
        }
    }
}
