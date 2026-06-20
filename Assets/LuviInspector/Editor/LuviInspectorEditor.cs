using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace LuviKunG.Inspector.Editor
{
    [CustomEditor(typeof(MonoBehaviour), true)]
    [CanEditMultipleObjects]
    public sealed class LuviInspectorMonoBehaviourEditor : LuviInspectorEditorBase { }

    [CustomEditor(typeof(ScriptableObject), true)]
    [CanEditMultipleObjects]
    public sealed class LuviInspectorScriptableObjectEditor : LuviInspectorEditorBase { }

    public abstract class LuviInspectorEditorBase : UnityEditor.Editor
    {
        private static GUIStyle s_boldFoldout;
        private static GUIStyle BoldFoldout =>
            s_boldFoldout ??= new GUIStyle(EditorStyles.foldout) { fontStyle = FontStyle.Bold };

        public override void OnInspectorGUI()
        {
            var targetType = target.GetType();

            if (!targetType.IsDefined(typeof(LuviInspectorAttribute), true))
            {
                DrawDefaultInspector();
                return;
            }

            serializedObject.Update();

            var classNote = targetType.GetCustomAttribute<NoteAttribute>();
            if (classNote != null)
                EditorGUILayout.HelpBox(classNote.Message, MessageType.None);

            var (flatItems, rootCategories) = InspectorBuilder.Build(serializedObject, targetType);

            foreach (var item in flatItems)
                DrawItem(item);

            foreach (var node in rootCategories)
                DrawCategoryNode(node, targetType);

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawCategoryNode(CategoryNode node, Type targetType)
        {
            if (!HasVisibleItems(node))
                return;

            var key = $"{targetType.FullName}/{node.FullPath}";
            bool expanded = SessionState.GetBool(key, true);
            bool newExpanded = EditorGUILayout.Foldout(expanded, node.Name, true, BoldFoldout);

            if (newExpanded != expanded)
                SessionState.SetBool(key, newExpanded);

            if (!newExpanded)
                return;

            EditorGUI.indentLevel++;

            foreach (var item in node.Items)
                DrawItem(item);

            foreach (var child in node.Children)
                DrawCategoryNode(child, targetType);

            EditorGUI.indentLevel--;
        }

        private bool HasVisibleItems(CategoryNode node)
        {
            foreach (var item in node.Items)
            {
                if (string.IsNullOrEmpty(item.ConditionMethod) || EvaluateCondition(item))
                    return true;
            }
            foreach (var child in node.Children)
            {
                if (HasVisibleItems(child))
                    return true;
            }
            return false;
        }

        private void DrawItem(InspectorItem item)
        {
            if (item.Kind == InspectorItemKind.Button)
            {
                if (!string.IsNullOrEmpty(item.ConditionMethod) && !EvaluateCondition(item))
                    return;
                if (!string.IsNullOrEmpty(item.Note))
                    EditorGUILayout.HelpBox(item.Note, MessageType.None);
                if (GUILayout.Button(item.ButtonLabel))
                {
                    foreach (var t in targets)
                        item.Method.Invoke(t, null);
                }
                return;
            }

            if (!string.IsNullOrEmpty(item.ConditionMethod) && !EvaluateCondition(item))
                return;

            if (!string.IsNullOrEmpty(item.Note))
                EditorGUILayout.HelpBox(item.Note, MessageType.None);

            EditorGUILayout.PropertyField(item.Property, new GUIContent(item.DisplayName), true);
        }

        private bool EvaluateCondition(InspectorItem item)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

            var type = target.GetType();
            MethodInfo method = null;
            while (type != null && type != typeof(UnityEngine.Object))
            {
                method = type.GetMethod(item.ConditionMethod, flags);
                if (method != null) break;
                type = type.BaseType;
            }

            if (method == null || method.ReturnType != typeof(bool) || method.GetParameters().Length > 0)
            {
                Debug.LogWarning(
                    $"[LuviInspector] [DisplayCondition] '{item.ConditionMethod}' not found on '{target.GetType().Name}' or is not a parameterless method returning bool.");
                return true;
            }

            return (bool)method.Invoke(target, null);
        }
    }
}
