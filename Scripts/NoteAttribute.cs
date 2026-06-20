using System;

namespace LuviKunG.Inspector
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Field | AttributeTargets.Method, Inherited = true)]
    public sealed class NoteAttribute : Attribute
    {
        public readonly string Message;

        public NoteAttribute(string message)
        {
            Message = message;
        }
    }
}
