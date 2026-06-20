using System;

namespace LuviKunG.Inspector
{
    [AttributeUsage(AttributeTargets.Method, Inherited = true)]
    public sealed class EditorButtonAttribute : Attribute
    {
        public readonly string Name;
        public readonly int Order;

        public EditorButtonAttribute(string name, int order = 0)
        {
            Name = name;
            Order = order;
        }
    }
}
