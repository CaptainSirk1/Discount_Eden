using System;

namespace PlanetGen.Tectonics
{
    /// <summary>
    /// Starts a collapsible inspector group at this field; the following fields belong to it until the next group.
    /// Drawn by the editor's FoldoutInspector (collapsed by default). Editor presentation only: no effect on
    /// serialisation or behaviour. Used instead of [Header], which Unity draws with each field and can't be folded.
    /// Groups with the same <see cref="Parent"/> are drawn inside one collapsible parent section. Top-level groups
    /// come first, then the parent sections in order of their first group (the groups need not be adjacent).
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class InspectorGroupAttribute : Attribute
    {
        public string Name { get; }
        /// <summary>Optional parent section; null or empty = top level.</summary>
        public string Parent { get; set; }
        public InspectorGroupAttribute(string name) { Name = name; }
    }
}
