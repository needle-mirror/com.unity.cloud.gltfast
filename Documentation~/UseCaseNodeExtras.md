# Use case: Inspect node `extras`

This use case describes how to make the `extras` property of a glTF&trade; node visible in the Inspector window, and how to read it from a script.

Digital content creation and CAD tools often put part and assembly meta-data &mdash; part numbers, material designations, revisions &mdash; in the `extras` property of a glTF node. glTFast can carry that data over to the instantiated `GameObject`, so you can select a part and see its meta-data.

If you need custom import behavior instead, for example your own component populated from your own keys, see [Use glTFast Add-on API](UseCaseCustomExtras.md).

To accomplish this use case, do the following:

1. Add assembly definitions
2. Enable node `extras` for an import
3. Inspect the imported meta-data
4. Read the meta-data from a script

## Before you start

Node `extras` components are added by an opt-in add-on. Be aware of the following:

* It applies to **runtime** imports. A glTF asset imported in the Editor (as a project asset) does not carry the components.
* Only [GameObjectInstantiator](xref:Unity.Cloud.Gltfast.GameObjectInstantiator) and types derived from it are supported. With a custom [IInstantiator](xref:Unity.Cloud.Gltfast.IInstantiator) no components are added and a warning is logged.
* A component is added for every node that has an `extras` property, including an empty object (`{}`) or array (`[]`). A node without `extras`, or with `"extras": null`, gets none.

## How do I...?

### Add assembly definitions

The `Unity.Cloud.Gltfast.Metadata` assembly is not auto-referenced. In your [assembly definition](https://docs.unity3d.com/Manual/ScriptCompilationAssemblyDefinitionFiles.html) file (`.asmdef` file), add the following references:

```json
  "references": [
    // Add these lines:
    "Unity.Cloud.Gltfast",
    "Unity.Cloud.Gltfast.Metadata",
    // Other references...
  ]
```

### Enable node `extras` for an import

Call [NodeExtrasAddonInstance.Enable](xref:Unity.Cloud.Gltfast.Metadata.NodeExtrasAddonInstance.Enable*) on a [GltfImport](xref:Unity.Cloud.Gltfast.GltfImport) before loading starts:

```csharp
var gltfImport = new GltfImport();
NodeExtrasAddonInstance.Enable(gltfImport);
await gltfImport.LoadAsync(uri);
await gltfImport.InstantiateMainSceneAsync(transform);
```

Enabling it per import keeps it opt-in: other imports in the same project are unaffected.

### Inspect the imported meta-data

Select a `GameObject` that was instantiated from a node with `extras`. Its **Gltf Node Extras** component shows the value:

* **Extras** displays the value as a tree. Objects and arrays are expandable; the number of members or elements is shown in the value column.
* **Raw JSON** shows the value verbatim, with a **Copy** button.

Select an entry in the tree to copy it to the clipboard, either with a shortcut or from its context menu:

* **Ctrl/Cmd+C** copies the value.
* **Ctrl/Cmd+Shift+C** copies the key.
* **Ctrl/Cmd+Alt+C** copies the key and the value.

Values are copied as JSON, so a string keeps its quotes and an object its braces. An array is copied without the enclosing brackets, which makes its elements paste-ready into an existing list.

The Inspector is read-only. Values are preserved exactly as the glTF declared them, including a number's original formatting. The properties of an object are not necessarily in the order the glTF JSON declared them in; the raw JSON shows the order actually stored.

### Read the meta-data from a script

[GltfNodeExtras.Extras](xref:Unity.Cloud.Gltfast.Metadata.GltfNodeExtras.Extras) returns an [ExtrasContainer](xref:Unity.Cloud.Gltfast.Schema.ExtrasContainer) &mdash; the same type as [Node.Extras](xref:Unity.Cloud.Gltfast.Schema.Node.Extras), so the traversal API is identical:

[!code-cs [node-extras-import](../Runtime/DocExamples/NodeExtrasImport.cs#NodeExtrasImport)]

The value is stored on the component as UTF-8 encoded JSON, so it does not depend on the `GltfImport` staying alive, and it survives serialization &mdash; including `Object.Instantiate`, so pooled or duplicated models keep their meta-data. Use [GltfNodeExtras.RawUtf8](xref:Unity.Cloud.Gltfast.Metadata.GltfNodeExtras.RawUtf8*) to forward, hash or store the JSON without parsing it.

## Trademarks

*Unity&reg;* is a registered trademark of [Unity Technologies][Unity].

*glTF&trade;* is a trademark of [The Khronos Group Inc][Khronos].

[Khronos]: https://www.khronos.org
[Unity]: https://unity.com
