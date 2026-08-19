using System.IO;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public static class NodeGraphAssetCreator
    {
        public static void CreateAsset<T>(string defaultName, string extension) where T : NodeGraphAsset
        {
            T asset = ScriptableObject.CreateInstance<T>();
            string path = AssetDatabase.GenerateUniqueAssetPath($"{GetSelectedFolder()}/{defaultName}.{extension}");

            ProjectWindowUtil.CreateAsset(asset, path);
        }

        private static string GetSelectedFolder()
        {
            foreach (Object obj in Selection.GetFiltered<Object>(SelectionMode.Assets))
            {
                string path = AssetDatabase.GetAssetPath(obj);
                if (string.IsNullOrEmpty(path)) continue;

                return File.Exists(path) ? Path.GetDirectoryName(path) : path;
            }

            return "Assets";
        }
    }
}
