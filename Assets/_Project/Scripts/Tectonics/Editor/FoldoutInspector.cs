using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace PlanetGen.Tectonics.MeshSim.EditorTools
{
    /// <summary>
    /// Inspector helpers for collapsible sections. Every section is collapsed by default; its open state is kept in
    /// EditorPrefs, so it stays as you left it across sessions.
    /// </summary>
    public static class FoldoutInspector
    {
        static GUIStyle _style;
        static GUIStyle Style => _style ??= new GUIStyle(EditorStyles.foldout) { fontStyle = FontStyle.Bold };

        /// <summary>A collapsible section header. Returns whether it is open. key identifies it (unique per inspector).</summary>
        public static bool Section(string key, string title, bool defaultOpen = false)
        {
            string pref = "DiscountEden.Fold." + key;
            bool open = EditorPrefs.GetBool(pref, defaultOpen);
            bool now = EditorGUILayout.Foldout(open, title, true, Style);
            if (now != open) EditorPrefs.SetBool(pref, now);
            return now;
        }

        /// <summary>
        /// Draws the object's serialized fields like the default inspector, but in collapsible groups started by
        /// <see cref="InspectorGroupAttribute"/>, with groups that name a parent nested in a collapsible parent
        /// section. Fields before the first group are drawn ungrouped. Returns true if anything changed.
        /// </summary>
        public static bool DrawGroupedProperties(SerializedObject so, string keyPrefix)
        {
            so.Update();
            EditorGUI.BeginChangeCheck();
            var type = so.targetObject.GetType();
            var loose = new List<SerializedProperty>();
            var groups = new List<Group>();
            Group cur = null;
            var it = so.GetIterator();
            bool enter = true;
            while (it.NextVisible(enter))
            {
                enter = false;
                if (it.propertyPath == "m_Script") continue;
                var a = FindField(type, it.name)?.GetCustomAttribute<InspectorGroupAttribute>();
                if (a != null) { cur = new Group { name = a.Name, parent = a.Parent }; groups.Add(cur); }
                (cur != null ? cur.props : loose).Add(it.Copy());
            }

            foreach (var p in loose) EditorGUILayout.PropertyField(p, true);
            foreach (var g in groups)
                if (string.IsNullOrEmpty(g.parent)) DrawGroup(g, keyPrefix);
            var parentsDrawn = new HashSet<string>();
            foreach (var g in groups)
            {
                if (string.IsNullOrEmpty(g.parent) || !parentsDrawn.Add(g.parent)) continue;
                EditorGUILayout.Space(1);
                if (!Section(keyPrefix + ".Parent." + g.parent, g.parent)) continue;
                EditorGUI.indentLevel++;
                foreach (var child in groups)
                    if (child.parent == g.parent) DrawGroup(child, keyPrefix);
                EditorGUI.indentLevel--;
            }
            bool changed = EditorGUI.EndChangeCheck();
            so.ApplyModifiedProperties();
            return changed;
        }

        class Group
        {
            public string name, parent;
            public readonly List<SerializedProperty> props = new List<SerializedProperty>();
        }

        static void DrawGroup(Group g, string keyPrefix)
        {
            EditorGUILayout.Space(1);
            if (!Section(keyPrefix + "." + g.name, g.name)) return;
            EditorGUI.indentLevel++;
            foreach (var p in g.props) EditorGUILayout.PropertyField(p, true);
            EditorGUI.indentLevel--;
        }

        static readonly Dictionary<(Type, string), FieldInfo> _fields = new Dictionary<(Type, string), FieldInfo>();

        static FieldInfo FindField(Type t, string name)
        {
            if (_fields.TryGetValue((t, name), out var f)) return f;
            for (var x = t; x != null && f == null; x = x.BaseType)
                f = x.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            _fields[(t, name)] = f;
            return f;
        }
    }
}
