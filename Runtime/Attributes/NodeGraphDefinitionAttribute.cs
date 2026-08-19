using System;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    [AttributeUsage(AttributeTargets.Class)]
    public class NodeGraphDefinitionAttribute : Attribute
    {
        public readonly string MenuName;
        public readonly string FileExtension;

        public NodeGraphDefinitionAttribute(string menuName, string fileExtension)
        {
            MenuName = menuName;
            FileExtension = fileExtension;
        }
    }
}
