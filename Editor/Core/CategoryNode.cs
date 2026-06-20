using System.Collections.Generic;

namespace LuviKunG.Inspector
{
    internal sealed class CategoryNode
    {
        public string Name;
        public string FullPath;
        public readonly List<InspectorItem> Items = new List<InspectorItem>();
        public readonly List<CategoryNode> Children = new List<CategoryNode>();
    }
}
