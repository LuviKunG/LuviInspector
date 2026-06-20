using System.Reflection;
using UnityEditor;

namespace LuviKunG.Inspector
{
    internal enum InspectorItemKind
    {
        Field,
        Button,
    }

    internal sealed class InspectorItem
    {
        public InspectorItemKind Kind;
        public SerializedProperty Property;
        public MethodInfo Method;
        public string DisplayName;
        public string ButtonLabel;
        public string[] CategoryPath;
        public int Order;
        public string Note;
        public string ConditionMethod;
    }
}
