using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public static class PortColorRegistry
    {
        private static readonly Color defaultColor = new(0.7f, 0.7f, 0.7f, 1f);
        private static Dictionary<Type, Color> cache;

        public static Color GetColor(Type dataType)
        {
            cache ??= BuildCache();
            return dataType != null && cache.TryGetValue(dataType, out Color color) ? color : defaultColor;
        }

        private static Dictionary<Type, Color> BuildCache()
        {
            Dictionary<Type, Color> result = new();

            foreach (Type type in TypeCache.GetTypesWithAttribute<PortColorAttribute>())
            {
                foreach (object attr in type.GetCustomAttributes(typeof(PortColorAttribute), false))
                {
                    PortColorAttribute portColor = (PortColorAttribute)attr;
                    result[portColor.DataType] = portColor.Color;
                }
            }

            return result;
        }
    }
}
