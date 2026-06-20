using System;

namespace LuviKunG.Inspector
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Method, Inherited = true)]
    public sealed class DisplayConditionAttribute : Attribute
    {
        public readonly string MethodName;

        public DisplayConditionAttribute(string value)
        {
            MethodName = value;
        }
    }
}
