using System;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class PortColorAttribute : Attribute
    {
        public readonly Type DataType;
        public readonly Color Color;

        public PortColorAttribute(Type dataType, float r, float g, float b, float a = 1f)
        {
            DataType = dataType;
            Color = new(r, g, b, a);
        }
    }
}
