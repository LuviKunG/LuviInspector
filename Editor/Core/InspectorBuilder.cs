using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace LuviKunG.Inspector
{
    internal static class InspectorBuilder
    {
        private static readonly BindingFlags MethodFlags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private static readonly BindingFlags FieldFlags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        public static (List<InspectorItem> flatItems, List<CategoryNode> rootCategories) Build(
            SerializedObject serializedObject, Type targetType)
        {
            var items = new List<InspectorItem>();
            CollectFields(serializedObject, targetType, items);
            CollectButtons(targetType, items);
            return BuildTree(items);
        }

        private static void CollectFields(SerializedObject serializedObject, Type targetType, List<InspectorItem> items)
        {
            var iterator = serializedObject.GetIterator();
            bool enterChildren = true;

            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;

                if (iterator.propertyPath == "m_Script")
                    continue;

                var fieldInfo = FindField(targetType, iterator.name);
                if (fieldInfo == null)
                    continue;

                var categoryAttr = fieldInfo.GetCustomAttribute<CategoryAttribute>();
                var displayNameAttr = fieldInfo.GetCustomAttribute<DisplayNameAttribute>();
                var noteAttr = fieldInfo.GetCustomAttribute<NoteAttribute>();
                var conditionAttr = fieldInfo.GetCustomAttribute<DisplayConditionAttribute>();

                var item = new InspectorItem
                {
                    Kind = InspectorItemKind.Field,
                    Property = iterator.Copy(),
                    DisplayName = displayNameAttr != null
                        ? displayNameAttr.Name
                        : ObjectNames.NicifyVariableName(iterator.name),
                    Note = noteAttr?.Message,
                    ConditionMethod = conditionAttr?.MethodName,
                };

                if (categoryAttr != null && !string.IsNullOrEmpty(categoryAttr.Category))
                {
                    item.CategoryPath = categoryAttr.Category.Split('/');
                    item.Order = categoryAttr.Order;
                }
                else
                {
                    item.CategoryPath = Array.Empty<string>();
                    item.Order = categoryAttr?.Order ?? 0;
                }

                items.Add(item);
            }
        }

        private static void CollectButtons(Type targetType, List<InspectorItem> items)
        {
            foreach (var method in targetType.GetMethods(MethodFlags))
            {
                var attr = method.GetCustomAttribute<EditorButtonAttribute>();
                if (attr == null)
                    continue;

                if (method.GetParameters().Length > 0)
                {
                    Debug.LogWarning(
                        $"[LuviInspector] '{targetType.Name}.{method.Name}' has parameters and cannot be used as an EditorButton.");
                    continue;
                }

                var categoryAttr = method.GetCustomAttribute<CategoryAttribute>();
                var conditionAttr = method.GetCustomAttribute<DisplayConditionAttribute>();
                var noteAttr = method.GetCustomAttribute<NoteAttribute>();

                items.Add(new InspectorItem
                {
                    Kind = InspectorItemKind.Button,
                    Method = method,
                    ButtonLabel = attr.Name,
                    Order = categoryAttr?.Order ?? attr.Order,
                    CategoryPath = categoryAttr != null && !string.IsNullOrEmpty(categoryAttr.Category)
                        ? categoryAttr.Category.Split('/')
                        : Array.Empty<string>(),
                    ConditionMethod = conditionAttr?.MethodName,
                    Note = noteAttr?.Message,
                });
            }
        }

        private static (List<InspectorItem> flatItems, List<CategoryNode> rootCategories) BuildTree(List<InspectorItem> items)
        {
            var flatItems = new List<InspectorItem>();
            var rootCategories = new List<CategoryNode>();

            foreach (var item in items)
            {
                if (item.CategoryPath.Length == 0)
                    flatItems.Add(item);
                else
                    InsertIntoTree(rootCategories, item, 0, string.Empty);
            }

            flatItems.Sort((a, b) => a.Order.CompareTo(b.Order));
            SortTree(rootCategories);

            return (flatItems, rootCategories);
        }

        private static void InsertIntoTree(List<CategoryNode> nodes, InspectorItem item, int depth, string parentPath)
        {
            var segmentName = item.CategoryPath[depth];
            var fullPath = parentPath.Length == 0 ? segmentName : parentPath + "/" + segmentName;

            CategoryNode node = null;
            foreach (var n in nodes)
            {
                if (n.Name == segmentName)
                {
                    node = n;
                    break;
                }
            }

            if (node == null)
            {
                node = new CategoryNode { Name = segmentName, FullPath = fullPath };
                nodes.Add(node);
            }

            if (depth == item.CategoryPath.Length - 1)
                node.Items.Add(item);
            else
                InsertIntoTree(node.Children, item, depth + 1, fullPath);
        }

        private static void SortTree(List<CategoryNode> nodes)
        {
            foreach (var node in nodes)
            {
                node.Items.Sort((a, b) => a.Order.CompareTo(b.Order));
                SortTree(node.Children);
            }
        }

        private static FieldInfo FindField(Type type, string fieldName)
        {
            while (type != null && type != typeof(UnityEngine.Object))
            {
                var field = type.GetField(fieldName, FieldFlags);
                if (field != null)
                    return field;
                type = type.BaseType;
            }
            return null;
        }
    }
}
