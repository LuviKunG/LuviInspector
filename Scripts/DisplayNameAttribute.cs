using System;

namespace LuviKunG.Inspector
{
    [AttributeUsage(AttributeTargets.Field, Inherited = true)]
    public sealed class DisplayNameAttribute : Attribute
    {
        public readonly string Name;

        public DisplayNameAttribute(string name)
        {
            Name = name;
        }
    }
}
