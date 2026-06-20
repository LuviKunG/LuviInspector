using System;

namespace LuviKunG.Inspector
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Method, Inherited = true)]
    public sealed class CategoryAttribute : Attribute
    {
        public readonly string Category;
        public readonly int Order;

        public CategoryAttribute(string category, int order = 0)
        {
            Category = category;
            Order = order;
        }
    }
}
