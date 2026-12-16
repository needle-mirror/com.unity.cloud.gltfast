// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using System.Text;
using Unity.Cloud.Gltfast.Objects;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Cloud.Gltfast.Metadata.Editor
{
    [CustomEditor(typeof(GltfNodeExtras))]
    class GltfNodeExtrasInspector : UnityEditor.Editor
    {
        // Guards against a pathological extras payload making the Inspector unresponsive. The raw JSON
        // stays complete either way, so nothing becomes unreachable.
        const int k_MaxEntries = 10000;

        // MultiColumnTreeView takes a complete TreeViewItemData hierarchy, so the walk cannot be driven
        // by expansion. Deferring it to the foldout is the available approximation: an unopened payload
        // costs nothing, and a large one is not walked until asked for.
        const int k_AutoExpandByteCount = 64 * 1024;

        int m_NextId;
        int m_EntryCount;

        readonly Dictionary<int, ExtrasEntry> m_Entries = new();

        enum CopyMode
        {
            Value,
            Key,
            KeyAndValue
        }

        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();

            if (target is not GltfNodeExtras component)
                return root;

            var raw = component.RawUtf8;
            if (raw.IsEmpty)
            {
                root.Add(new HelpBox("No extras members.", HelpBoxMessageType.Info));
                return root;
            }

            var json = Encoding.UTF8.GetString(raw);

            var properties = new Foldout
            {
                text = "Extras",
                value = raw.Length <= k_AutoExpandByteCount
            };
            root.Add(properties);

            if (properties.value)
                FillProperties(properties, component);
            else
                properties.RegisterValueChangedCallback(evt => OnPropertiesToggled(evt, properties, component));

            var rawJson = new Foldout { text = "Raw JSON", value = false };
            rawJson.Add(new TextField
            {
                value = json,
                multiline = true,
                isReadOnly = true,
                style = { maxHeight = 200 }
            });
            rawJson.Add(new Button(() => EditorGUIUtility.systemCopyBuffer = json) { text = "Copy" });
            root.Add(rawJson);

            return root;
        }

        void OnPropertiesToggled(ChangeEvent<bool> evt, Foldout properties, GltfNodeExtras component)
        {
            if (!evt.newValue || properties.contentContainer.childCount > 0)
                return;
            FillProperties(properties, component);
        }

        void FillProperties(Foldout properties, GltfNodeExtras component)
        {
            var extras = component.Extras;
            if (extras == null)
            {
                properties.Add(new HelpBox(
                    "The extras payload could not be parsed. See the raw JSON below.",
                    HelpBoxMessageType.Error));
                return;
            }

            m_NextId = 0;
            m_EntryCount = 0;
            m_Entries.Clear();

            var roots = new List<TreeViewItemData<ExtrasEntry>>();
            if (extras.Kind == ValueKind.Object)
            {
                foreach (var property in extras)
                {
                    if (m_EntryCount >= k_MaxEntries)
                        break;
                    roots.Add(BuildItem(property.Key, -1, property.Value, -1));
                }
            }
            else
            {
                // A non-object extras has no properties. Show the single value it does have.
                roots.Add(BuildItem(
                    $"({extras.Kind.ToString().ToLowerInvariant()})", -1, extras.RawValue, -1));
            }

            if (roots.Count == 0)
            {
                properties.Add(new Label("Empty object."));
                return;
            }

            properties.Add(CreateTreeView(roots));

            if (m_EntryCount >= k_MaxEntries)
            {
                properties.Add(new HelpBox(
                    $"Stopped after {k_MaxEntries} entries. The raw JSON below is complete.",
                    HelpBoxMessageType.Warning));
            }
        }

        MultiColumnTreeView CreateTreeView(IList<TreeViewItemData<ExtrasEntry>> roots)
        {
            var treeView = new MultiColumnTreeView
            {
                style = { minHeight = 60, maxHeight = 400 },
                selectionType = SelectionType.Single
            };

            VisualElement MakeCell()
            {
                var cell = new Label
                {
                    style = { unityTextAlign = TextAnchor.MiddleLeft, overflow = Overflow.Hidden }
                };
                cell.AddManipulator(new ContextualMenuManipulator(evt => PopulateCopyMenu(evt, treeView, cell)));
                return cell;
            }

            void BindCell(VisualElement element, int index, bool value)
            {
                // The context menu acts on the clicked cell rather than on the selection, so every cell
                // has to know which item it currently shows.
                element.userData = treeView.GetIdForIndex(index);
                var entry = treeView.GetItemDataForIndex<ExtrasEntry>(index);
                ((Label)element).text = value ? entry.Value : entry.Key;
            }

            treeView.columns.Add(new Column
            {
                name = "name",
                title = "Name",
                width = 200,
                minWidth = 60,
                makeCell = MakeCell,
                bindCell = (element, index) => BindCell(element, index, false)
            });
            treeView.columns.Add(new Column
            {
                name = "value",
                title = "Value",
                minWidth = 100,
                stretchable = true,
                makeCell = MakeCell,
                bindCell = (element, index) => BindCell(element, index, true)
            });

            treeView.RegisterCallback<KeyDownEvent>(evt => OnKeyDown(evt, treeView));

            treeView.SetRootItems(roots);
            return treeView;
        }

        void OnKeyDown(KeyDownEvent evt, MultiColumnTreeView treeView)
        {
            if (evt.keyCode != KeyCode.C || !evt.actionKey)
                return;

            var index = treeView.selectedIndex;
            if (index < 0)
                return;

            var mode = evt.shiftKey
                ? CopyMode.Key
                : evt.altKey
                    ? CopyMode.KeyAndValue
                    : CopyMode.Value;
            Copy(treeView.GetIdForIndex(index), mode);

            // Otherwise the Editor's Copy shortcut duplicates the selected GameObject's component.
            evt.StopPropagation();
        }

        void PopulateCopyMenu(ContextualMenuPopulateEvent evt, MultiColumnTreeView treeView, VisualElement cell)
        {
            if (cell.userData is not int id)
                return;

            treeView.SetSelectionById(id);
            evt.menu.AppendAction("Copy Value", _ => Copy(id, CopyMode.Value));
            evt.menu.AppendAction("Copy Key", _ => Copy(id, CopyMode.Key));
            evt.menu.AppendAction("Copy Key and Value", _ => Copy(id, CopyMode.KeyAndValue));
        }

        void Copy(int id, CopyMode mode)
        {
            var text = GetCopyText(id, mode);
            if (text != null)
                EditorGUIUtility.systemCopyBuffer = text;
        }

        string GetCopyText(int id, CopyMode mode)
        {
            if (!m_Entries.TryGetValue(id, out var entry))
                return null;

            if (mode == CopyMode.Key)
                return entry.Key;

            if (target is not GltfNodeExtras component || component.Extras == null)
                return null;

            var value = GetValueText(component.Extras, id);
            if (value == null)
                return null;

            return mode == CopyMode.Value ? value : $"{entry.Key}: {value}";
        }

        // The tree stores display text only, so the value is resolved from the payload on demand. That
        // keeps a large extras from being duplicated once per nesting level just to be copyable.
        string GetValueText(ExtrasContainer extras, int id)
        {
            var path = new List<ExtrasEntry>();
            for (var current = id; current >= 0;)
            {
                if (!m_Entries.TryGetValue(current, out var entry))
                    return null;
                path.Add(entry);
                current = entry.ParentId;
            }
            path.Reverse();

            Value value;
            if (extras.Kind == ValueKind.Object)
            {
                if (!extras.ContainsKey(path[0].Key))
                    return null;
                value = extras[path[0].Key];
            }
            else
            {
                // The single root item stands for the non-object extras itself.
                value = extras.RawValue;
            }

            for (var i = 1; i < path.Count; i++)
            {
                var segment = path[i];
                if (value.Kind == ValueKind.Array)
                {
                    if (segment.Index >= value.ArrayLength)
                        return null;
                    value = value[segment.Index];
                }
                else if (value.Kind == ValueKind.Object)
                {
                    // By position, not by key: a nested object may repeat a key, and a key lookup
                    // would resolve every occurrence to the last one.
                    if (!TryGetPropertyAt(value, segment.Index, out var child))
                        return null;
                    value = child;
                }
                else
                {
                    return null;
                }
            }

            var raw = value.GetRawText();
            return value.Kind == ValueKind.Array
                ? raw.Substring(1, raw.Length - 2).Trim()
                : raw;
        }

        static bool TryGetPropertyAt(Value value, int position, out Value property)
        {
            var current = 0;
            foreach (var candidate in value.EnumerateObject())
            {
                if (current++ == position)
                {
                    property = candidate.Value;
                    return true;
                }
            }

            property = default;
            return false;
        }

        TreeViewItemData<ExtrasEntry> BuildItem(string key, int itemIndex, Value value, int parentId)
        {
            var id = m_NextId++;
            List<TreeViewItemData<ExtrasEntry>> children = null;
            string display;

            switch (value.Kind)
            {
                case ValueKind.Object:
                    children = new List<TreeViewItemData<ExtrasEntry>>();
                    var position = 0;
                    foreach (var property in value.EnumerateObject())
                    {
                        if (m_EntryCount >= k_MaxEntries)
                            break;
                        children.Add(BuildItem(property.Key, position++, property.Value, id));
                    }
                    display = $"{{{children.Count}}}";
                    break;

                case ValueKind.Array:
                    children = new List<TreeViewItemData<ExtrasEntry>>();
                    var length = value.ArrayLength;
                    for (var index = 0; index < length; index++)
                    {
                        if (m_EntryCount >= k_MaxEntries)
                            break;
                        children.Add(BuildItem($"[{index}]", index, value[index], id));
                    }
                    display = $"[{length}]";
                    break;

                default:
                    display = value.GetRawText();
                    break;
            }

            m_EntryCount++;
            var entry = new ExtrasEntry(key, display, itemIndex, parentId);
            m_Entries[id] = entry;
            return new TreeViewItemData<ExtrasEntry>(
                id,
                entry,
                children != null && children.Count > 0 ? children : null);
        }

        readonly struct ExtrasEntry
        {
            public ExtrasEntry(string key, string value, int index, int parentId)
            {
                Key = key;
                Value = value;
                Index = index;
                ParentId = parentId;
            }

            public string Key { get; }
            public string Value { get; }

            /// <summary>Position within the parent array or object, or -1 for a root item.</summary>
            public int Index { get; }

            public int ParentId { get; }
        }
    }
}
