# Runtime Loading

You can load a glTF&trade; asset from an URL or a file path.

> [!NOTE]
> By default glTFs are loaded via [UnityWebRequests](https://docs.unity3d.com/ScriptReference/Networking.UnityWebRequest.html). File paths thus have to be prefixed with `file://` in the Unity Editor and on certain platforms (e.g. iOS).

## Runtime Loading via Component

Add a [GltfAsset] component to a GameObject. It offers a lot of settings for import and instantiation.

![GltfAsset component][gltfasset_component]

## Runtime Loading via Script

Conveniently you can re-use the [GltfAsset] component to load from script:

[!code-cs [load-via-component](../Runtime/DocExamples/LoadGltfFromMemory.cs#LoadViaComponent)]

To load from sources other than a URI or for advanced [customization](#customize-loading-behavior), loading is performed with these generalized steps:

1. Create a [GltfImport] instance.
2. Call one of the instance's loading methods, depending on your source.
   - From URI, [LoadAsync(Uri,…)](xref:Unity.Cloud.Gltfast.GltfImportBase.LoadAsync(System.Uri,Unity.Cloud.Gltfast.ImportSettings,System.Threading.CancellationToken)) or [LoadAsync(string,…)](xref:Unity.Cloud.Gltfast.GltfImportBase.LoadAsync(System.String,Unity.Cloud.Gltfast.ImportSettings,System.Threading.CancellationToken))
   - From a buffer [LoadAsync(NativeArray&lt;byte&gt;.ReadOnly,…)](xref:Unity.Cloud.Gltfast.GltfImportBase.LoadAsync(Unity.Collections.NativeArray{System.Byte}.ReadOnly,System.Uri,Unity.Cloud.Gltfast.ImportSettings,System.Threading.CancellationToken))
   - From a managed buffer [LoadAsync(byte[],…)](xref:Unity.Cloud.Gltfast.GltfImportBase.LoadAsync(System.Byte[],System.Uri,Unity.Cloud.Gltfast.ImportSettings,System.Threading.CancellationToken))
   - From a file path [LoadFileAsync(string,…)](xref:Unity.Cloud.Gltfast.GltfImportBase.LoadFileAsync*)
   - From a glTF JSON string [LoadGltfJsonAsync(string,…)][GltfImportLoadGltfJson]
   - From a [Stream] [LoadStreamAsync(Stream,…)][GltfImportLoadStream]
3. Instantiate one ore more scenes however often you need.
   - The main scene [InstantiateMainSceneAsync](xref:Unity.Cloud.Gltfast.GltfImportBase.InstantiateMainSceneAsync*)
   - Or select one by index [InstantiateSceneAsync](xref:Unity.Cloud.Gltfast.GltfImportBase.InstantiateSceneAsync*)
4. Destroy your scene instances after they're no longer needed.
5. Call [Dispose](xref:Unity.Cloud.Gltfast.GltfImportBase.Dispose) on your [GltfImport] instance.

Both the loading and instantiation methods return a boolean value indicating if the procedure was successful.

> [!IMPORTANT]
> Loading/instantiation methods returning `true` merely indicates that no critical error occurred. That includes partially loaded scenes (e.g. a texture failed to load). To enforce stricter behavior one has to consider the log items in addition (see [Logging](#logging)).

### Example: Load from byte array

[!code-cs [load-gltf-from-memory](../Runtime/DocExamples/LoadGltfFromMemory.cs#LoadGltfFromMemory)]

> [!TIP]
> Provide the original URI of glTF-binary file as `uri` parameter to [LoadAsync][GltfImportLoad], so that it is able to resolve relative URIs in non-self-contained glTFs.

### Example: Load from NativeArray

> [!IMPORTANT]
> The buffer you pass to [LoadAsync][GltfImportLoad] is not copied. It has to stay allocated and unmodified until the returned `Task` completed, because glTFast reads from it throughout loading, potentially from worker threads. When loading from a [NativeArray&lt;byte&gt;.ReadOnly][NativeArrayReadOnly], you keep ownership of the underlying [NativeArray&lt;byte&gt;][NativeArray] and thus have to dispose of it *after* awaiting. A [lease](#reading-buffer-data) on the glTF asset's buffer data reads from the same memory, so the array also has to outlive every lease.

[!code-cs [load-gltf-from-native-array](../Runtime/DocExamples/LoadGltfFromMemory.cs#LoadGltfFromNativeArray)]

Disposing of the data earlier results in undefined behavior (a safety check exception in the Unity Editor, invalid reads otherwise). Do **not** do this:

[!code-cs [load-gltf-from-native-array-invalid](../Runtime/DocExamples/LoadGltfFromMemory.cs#LoadGltfFromNativeArrayInvalid)]

## Customize loading behavior

Loading via script allows you to:

- Custom download or file loading behavior (see [`IDownloadProvider`][IDownload])
- Customize loading behavior (like texture settings) via [`ImportSettings`](#import-settings)
- Custom material generation (see [`IMaterialGenerator`][IMaterialGenerator]])
- Customize [instantiation](#instantiation)
- Load glTF once and instantiate its scenes many times (see example [below](#custom-post-loading-behavior))
- Access data of glTF scene (for example get material; see example [below](#custom-post-loading-behavior))
- [Logging](#logging) allows reacting to and communicating incidents during loading and instantiation
- Tweak and optimize loading performance

### Import Settings

All [`GltfImport.LoadAsync`][GltfImportLoad] overloads accept an optional instance of [`ImportSettings`][ImportSettings] as parameter. Have a look at this class to see all options available. Here's an example usage:

[!code-cs [import-settings](../Runtime/DocExamples/LoadGltfFromMemory.cs#ImportSettings)]

#### Readable Mesh Data

Imported meshes stay readable ([`Mesh.isReadable`](https://docs.unity3d.com/ScriptReference/Mesh-isReadable.html)) by default, so they can be used as physics colliders or read back on the CPU.

[ImportSettings.MeshDataHandling](xref:Unity.Cloud.Gltfast.ImportSettings.MeshDataHandling) controls when mesh data is uploaded to the GPU and whether its CPU copy is kept:

| Value | Upload | Readable afterwards |
| - | - | - |
| `UploadOnFirstUse` (default) | on first use | yes |
| `UploadImmediately` | as soon as the mesh was created | yes |
| `UploadImmediatelyAndRelease` | as soon as the mesh was created | no |

`UploadImmediatelyAndRelease` frees the CPU copy (see [`markNoLongerReadable`](https://docs.unity3d.com/ScriptReference/Mesh.UploadMeshData.html)), which lowers memory use but makes the mesh unusable as a physics collider or for CPU read-back.

In the Editor outside Play Mode the setting is ignored and mesh data is always kept readable, since releasing the CPU copy would leave a serialized mesh without its vertex data. That covers asset imports and editor tooling alike; the setting takes effect in Play Mode and in players.

#### Bone Weights

Arbitrary (and potentially broken) input data is a challenge to software's robustness and safety. Correcting it costs performance, so it is opt-in.

Set [ImportSettings.NormalizeBoneWeights](xref:Unity.Cloud.Gltfast.ImportSettings.NormalizeBoneWeights) to re-normalize imported bone weights whose sum deviates from one. Enable it if you are not in control over what content your application may end up loading and you cannot test up front.

### Custom Post-Loading Behavior

The async `LoadAsync` method can be awaited and followed up by custom behavior.

[!code-cs [instantiation](../Runtime/DocExamples/LoadGltfFromMemory.cs#Instantiation)]

### Reading Buffer Data

[`IGltfBufferData`][IGltfBufferData] provides read access to a glTF asset's buffer view and accessor data, for example to run your own analysis or feed a Burst job.

Buffer data comes with a lease: the import keeps its buffers alive until every lease is disposed. A [NativeArray&lt;byte&gt;][NativeArray] you passed to [LoadAsync][GltfImportLoad] is the exception: the lease reads from it without keeping it alive, so it has to outlive every lease (see [Load from NativeArray](#example-load-from-nativearray)). Buffer data only exists while an import is running, so the entry point is the [`IBufferDataConsumer`][IBufferDataConsumer] add-on hook, which is called once every buffer is loaded and before the import converts that data into Unity resources.

[!code-cs [buffer-data-addon](../Runtime/DocExamples/BufferDataAccess.cs#PositionSumAddon)]

Inject the add-on before loading:

[!code-cs [read-buffer-data](../Runtime/DocExamples/BufferDataAccess.cs#ReadBufferDataDuringImport)]

The lease handed to the hook is disposed as soon as the hook returns. To keep reading after the import finished, lease your own via [`GltfImport.LeaseBufferData`][LeaseBufferData] and dispose it when done:

[!code-cs [retain-buffer-data](../Runtime/DocExamples/BufferDataAccess.cs#RetainBufferDataBeyondImport)]

Data is provided in glTF's own coordinate system and value range. No conversion, normalization or coordinate flip is applied — use `ComponentType`, `Type` and `Normalized` on the [`Accessor`][Accessor] to interpret it. Sparse accessors are not provided.

Use it from the main thread. The containers it provides may be read from C# jobs and from threads of your own, for as long as the lease has not been disposed. The hook is called on the main thread and has to return on it, so schedule jobs or start threads in between when the work is heavy.

Add-ons implementing the hook are invoked in unspecified order and potentially concurrently, so do not assume yours is the only one running, or that it runs before or after another. The glTF asset is read-only there: allocate and create resources of your own freely, but do not modify the [`Root`][Root], any glTF object or any buffer data.

[IGltfBufferData]: xref:Unity.Cloud.Gltfast.IGltfBufferData
[IBufferDataConsumer]: xref:Unity.Cloud.Gltfast.Addons.IBufferDataConsumer
[LeaseBufferData]: xref:Unity.Cloud.Gltfast.GltfImport.LeaseBufferData*
[Root]: xref:Unity.Cloud.Gltfast.Objects.Root
[Accessor]: xref:Unity.Cloud.Gltfast.Objects.Accessor

### Omitting or Generating Meshes

An add-on that represents mesh primitives by means of its own, for example a glTF extension that is rendered by something other than a mesh, implements [`IMeshGenerator`][IMeshGenerator]. The import calls its [`GetMeshPrimitiveHandling`][GetMeshPrimitiveHandling] once per mesh primitive, on the main thread, after every [`IBufferDataConsumer`][IBufferDataConsumer] has run, and the add-on answers with a [`MeshPrimitiveHandling`][MeshPrimitiveHandling]:

| Handling | What the import does |
| - | - |
| `Default` | Asks the next add-on, and finally imports the mesh primitive as usual. |
| `Omit` | Builds and instantiates nothing for it: no Unity mesh, renderer or material. |
| `Generate` | Has the add-on create the Unity mesh, in [`GenerateMeshAsync`][GenerateMeshAsync]. |

Add-ons are asked in the order they were added, and the first one that answers other than `Default` decides. While the *Draco for Unity* package is installed, glTFast's own Draco add-on is asked first and generates every Draco-compressed mesh primitive. The import does not load the accessors of a mesh primitive an add-on omits or generates, except a generated mesh primitive's morph target accessors, and never puts mesh primitives with different handling, or handled by different add-ons, into the same Unity mesh.

An omitted mesh primitive appears in a scene instance only through the add-on. Subscribe to the instantiator's events in `Inject(IInstantiator)`, for example [`GameObjectInstantiator.NodeCreated`][NodeCreated]. `Inject(IInstantiator)` is called once per instantiated scene, so unsubscribe when the scene ends, for example on [`GameObjectInstantiator.EndSceneCompleted`][EndSceneCompleted]:

[!code-cs [points-marker-addon](../Runtime/DocExamples/PointsMarkerAddon.cs#PointsMarkerAddon)]

An add-on that omits mesh primitives must handle or report every instantiator it receives in `Inject(IInstantiator)`. An instantiator it does not handle, such as `EntityInstantiator` for an add-on written for GameObjects, shows nothing for an omitted mesh primitive, and the user is left without a hint. Instancing, skins and morph targets on an omitted mesh primitive's node are the add-on's to apply or to report as well.

An add-on that answers `Generate` implements `GenerateMeshAsync`. The import groups the generated mesh primitives of one mesh into sets by their vertex attributes, and calls it once per set, even for a set whose mesh primitives refer to the same accessors as a set of another mesh. It does so on the main thread while it prepares, before it awaits any of the returned tasks. Work before the method's first `await` runs on the main thread, so start long work on a job or thread there. The Unity mesh of the [`GeneratedMesh`][GeneratedMesh] it returns has one sub-mesh per mesh primitive, in the order of the primitive indices passed, and is instantiated like any other mesh, materials included. Once returned, it belongs to the import. Until then, and when the task fails or is cancelled, whatever the add-on created is its own to release. The import awaits every task it started before it disposes the add-on, even after it was disposed or failed, so a task that never completes keeps the load from ending. To share one Unity mesh between sets, for example between glTF meshes that refer to the same data, return the same task for each of them; the import keeps and destroys the mesh once. The shared mesh is built for the set the task was first returned for, with that set's sub-meshes and morph targets, so share a task only between sets that mesh suits. The import applies the mesh primitives' morph targets to a generated mesh when its [`AcceptsMorphTargets`][AcceptsMorphTargets] is `true` and the mesh has as many vertices as their `POSITION` accessors together. When it is `true` and a morph target cannot be read, the import destroys the mesh and fails. Otherwise it adds none, and logs a warning when it drops them. Answer `false` for a mesh whose vertices may be reordered, added or removed, since morph targets applied to it would deform it wrongly.

An exception the method throws, or one from a task whose mesh the import still needs, ends the load with that exception. An exception from any other task is discarded. A `null` task, or a task whose mesh is `null`, fails the import. The import logs an error for a `null` task but none for a `null` mesh, so the add-on reports why through the import's [`ICodeLogger`][ICodeLogger].

[IMeshGenerator]: xref:Unity.Cloud.Gltfast.Addons.IMeshGenerator
[GetMeshPrimitiveHandling]: xref:Unity.Cloud.Gltfast.Addons.IMeshGenerator.GetMeshPrimitiveHandling*
[MeshPrimitiveHandling]: xref:Unity.Cloud.Gltfast.Addons.MeshPrimitiveHandling
[GenerateMeshAsync]: xref:Unity.Cloud.Gltfast.Addons.IMeshGenerator.GenerateMeshAsync*
[GeneratedMesh]: xref:Unity.Cloud.Gltfast.Addons.GeneratedMesh
[AcceptsMorphTargets]: xref:Unity.Cloud.Gltfast.Addons.GeneratedMesh.AcceptsMorphTargets
[NodeCreated]: xref:Unity.Cloud.Gltfast.GameObjectInstantiator.NodeCreated
[EndSceneCompleted]: xref:Unity.Cloud.Gltfast.GameObjectInstantiator.EndSceneCompleted

### Loading Images

An import add-on that creates Unity textures from image data by means of its own, for example to decode an image format glTFast does not support or to pick a GPU format of its choice, implements [`ITextureImageLoader`][ITextureImageLoader]. The import calls its [`LoadImageAsync`][LoadImageAsync] once per image load, passing an [`ImageLoadSettings`][ImageLoadSettings] that says how to create the texture.

Its [`Channels`][Channels], a [`TextureChannels`][TextureChannels] mask, holds the channels of the image that the glTF asset's materials read, as the glTF specification defines for each material texture slot:

| Channels | Material texture slots |
| - | - |
| `Rgb`, plus `Alpha` unless the material's alpha mode is `OPAQUE` | base color, `KHR_materials_pbrSpecularGlossiness` diffuse |
| `Green` and `Blue` | metallic-roughness |
| `Rgb` | normal, emissive, `KHR_materials_clearcoat` normal, `KHR_materials_sheen` color, `KHR_materials_specular` color |
| `Red` | occlusion, `KHR_materials_transmission`, `KHR_materials_clearcoat` |
| `Rgba` | `KHR_materials_pbrSpecularGlossiness` specular-glossiness |
| `Green` | `KHR_materials_clearcoat` roughness |
| `Alpha` | `KHR_materials_sheen` roughness, `KHR_materials_specular` |

An alpha mode glTFast does not know counts as not `OPAQUE`. When glTFast cannot tell which channels are read, it passes `Rgba`: for a texture no material uses, and for a texture a material uses through a glTF extension glTFast does not support. It never passes `None`.

Several textures may share one image load, when they refer to the same image, with the same or with different samplers. That load's mask is the union of the masks of all of them.

The storage format is the loader's choice. For example, metallic-roughness reads green and blue, so a loader picks a three-channel format, or a two-channel format together with a shader of its own that reads the channels from where it stored them.

[ITextureImageLoader]: xref:Unity.Cloud.Gltfast.ITextureImageLoader
[LoadImageAsync]: xref:Unity.Cloud.Gltfast.ITextureImageLoader.LoadImageAsync*
[ImageLoadSettings]: xref:Unity.Cloud.Gltfast.ImageLoadSettings
[Channels]: xref:Unity.Cloud.Gltfast.ImageLoadSettings.Channels
[TextureChannels]: xref:Unity.Cloud.Gltfast.TextureChannels

### Instantiation

Creating actual GameObjects (or Entities) from the imported data (nodes, meshes, materials) is called instantiation.

You can customize it by providing an implementation of [`IInstantiator<TScene>`][IInstantiatorGeneric] (see [source][IInstantiatorGeneric] and the reference implementation [`GameObjectInstantiator`][GameObjectInstantiator] for details).

Inject your custom instantiation like so

```csharp
public class YourSceneInstance : Unity.Cloud.Gltfast.ISceneInstance {
  // Your data here
}

public class YourCustomInstantiator : Unity.Cloud.Gltfast.IInstantiator<YourSceneInstance> {
  // Your code here
}
…

  // In your custom post-loading script, use it like this
  YourSceneInstance scene = await gltfAsset.InstantiateMainSceneAsync( new YourCustomInstantiator() );
```

#### GameObjectInstantiator Setup

The [`GameObjectInstantiator`][GameObjectInstantiator] accepts [InstantiationSettings][InstantiationSettings]) via the constructor's `settings` parameter.

##### `SkinUpdateWhenOffscreen`

Meshes that are skinned or have morph targets and are animated might move way outside their initial bounding box and thus break the culling. To prevent this the `SkinnedMeshRenderer`'s *Update When Offscreen* property is enabled by default. This comes at a runtime performance cost (see [Determining a GameObject’s visibility](https://docs.unity3d.com/2021.2/Documentation/Manual/class-SkinnedMeshRenderer.html) from the documentation).

You can disable this by setting `SkinUpdateWhenOffscreen` to false.

##### `Layer`

Instantiated `GameObject`s will be assigned to this [layer](https://docs.unity3d.com/Manual/Layers.html).

##### `Mask`

Allows you to filter components based on types (e.g. Meshes, Animation, Cameras or Lights).

##### `LightIntensityFactor`

Whenever glTF lights appear too bright or dim, you can use this setting to adjust their intensity, which are multiplied by this factor.

Two common use-cases are

1. Scale-down (physically correct) intensities to compensate for the missing exposure control (or high sensitivity) of a render pipeline (e.g. Universal or Built-in Render Pipeline)
2. Boost implausibly low light intensities

See [Physical Light Units in glTF](./LightUnits.md) for a detailed explanation.

##### `SceneObjectCreation`

Determines whether a dedicated GameObject/Entity representing the scene should get created (or the provided root `Transform` is used as scene root; see [SceneObjectCreation][SceneObjectCreation]).

- `Always`: Create a dedicated scene root GameObject/Entity
- `Never`: Always use the provided `Transform` as scene root.
- `WhenMultipleRootNodes`: Create a scene object only if there is more than one root level node.

#### Instance Access

After a glTF scene was instanced, you can access selected components for further adjustments. Some of those are:

- Animation
- Cameras
- Lights

[`GameObjectInstantiator`][GameObjectInstantiator] provides a [`GameObjectSceneInstance`][GameObjectSceneInstance] for that purpose. Here's some code that demonstrates how to access it

[!code-cs [SceneInstanceAccess](../Runtime/DocExamples/LoadGltfFromMemory.cs#SceneInstanceAccess)]

`InstantiateMainSceneAsync`/`InstantiateSceneAsync` return that [`GameObjectSceneInstance`][GameObjectSceneInstance] directly (`null` if nothing was instantiated), so the `Transform`-parented overloads give you one without constructing an instantiator yourself.

### Logging

When loading a glTF file, *Unity glTFast* logs messages of varying severity (errors, warnings or infos). Developers can choose what to make of those log messages. Examples:

- Log to console in readable form
- React to non-critical errors (like an image texture failed to load) in a nuanced way
- Feed the information into an analytics framework
- Display details to the users

The [GltfAsset] component logs all of those messages to the console by default.

You can customize logging by providing an implementation of [ICodeLogger][ICodeLogger] to the constructors of [GltfImport] or [GameObjectInstantiator].

> [!IMPORTANT]
> Not providing an `ICodeLogger` will disable logging altogether, which makes finding the cause of problems hard! Always use a logger like the `ConsoleLogger` during development.

There are two common implementations bundled. The [ConsoleLogger][ConsoleLogger], which logs straight to console and [CollectingLogger][CollectingLogger], which stores messages in a list for users to process.

Look into [ICodeLogger][ICodeLogger] and [LogMessages][LogMessages] for details.

### Tune loading performance

When loading glTFs, *Unity glTFast* let's you optimize towards one of two diametrical goals

- A stable frame rate
- Fastest loading time

By default, glTFast spends at most half the target frame time per frame on main-thread work and defers the rest to later frames. All imports, instantiations and exports share this one [FrameBudget] per frame, so loading many glTF files at once does not block the game loop for longer than loading a single one.

Tune the budget for the whole application through [FrameBudget.Default]. It takes effect immediately, including for operations already running, so you can switch it at runtime, for example while a loading screen is shown:

```csharp
// Fastest loading, while a loading screen hides any stutter.
FrameBudget.Default = FrameBudget.Unlimited;

// A stable frame rate during gameplay: at most 4 ms per frame.
FrameBudget.Default = FrameBudget.FromMilliseconds(4);

// Relative to Application.targetFrameRate (30 fps is assumed while none is set). This is the default.
FrameBudget.Default = FrameBudget.FromTargetFrameTime(.5f);
```

To give a single operation its own budget, pass it to the [GltfImport] constructor (or `GltfAsset.LoadAsync`, `GameObjectExport`):

[!code-cs [CustomFrameBudget](../Runtime/DocExamples/LoadGltfFromMemory.cs#CustomFrameBudget)]

> [!NOTE]
> Depending on your glTF scene, an unlimited budget may block the main thread for up to multiple seconds. Be sure to not do this during critical game play action.
>
> A budget does **not** guarantee a stutter free frame rate. This is because some sub tasks of the loading routine (like uploading a texture to the GPU) may take too long, cannot be interrupted and **have** to be done on the main thread.

### Disposing Resources

When you no longer need a loaded instance of a glTF scene you might want to remove it and free up all its resources (mainly memory). For that purpose [`GltfImport`][GltfImport] implements `IDisposable`. Calling [`GltfImport.Dispose`][GltfImportDispose] will destroy all its resources, regardless whether there's still an instance that might references them. Calling it while loading is still in progress stops the load, which then returns `false`.

## Trademarks

*Unity&reg;* is a registered trademark of [Unity Technologies][Unity].

*Khronos&reg;* is a registered trademark and *glTF&trade;* is a trademark of [The Khronos Group Inc][Khronos].

[CollectingLogger]: xref:Unity.Cloud.Gltfast.Logging.CollectingLogger
[ConsoleLogger]: xref:Unity.Cloud.Gltfast.Logging.ConsoleLogger
[FrameBudget]: xref:Unity.Cloud.Gltfast.FrameBudget
[FrameBudget.Default]: xref:Unity.Cloud.Gltfast.FrameBudget.Default
[GltfAsset]: xref:Unity.Cloud.Gltfast.GltfAsset
[GltfImport]: xref:Unity.Cloud.Gltfast.GltfImport
[GltfImportDispose]: xref:Unity.Cloud.Gltfast.GltfImportBase.Dispose
[GltfImportLoad]: xref:Unity.Cloud.Gltfast.GltfImportBase.LoadAsync*
[GltfImportLoadGltfJson]: xref:Unity.Cloud.Gltfast.GltfImportBase.LoadGltfJsonAsync*
[GltfImportLoadStream]: xref:Unity.Cloud.Gltfast.GltfImportBase.LoadStreamAsync*
[GameObjectInstantiator]: xref:Unity.Cloud.Gltfast.GameObjectInstantiator
[gltfasset_component]: Images/gltfasset_component.png  "Inspector showing a GltfAsset component added to a GameObject"
[ICodeLogger]: xref:Unity.Cloud.Gltfast.Logging.ICodeLogger
[IDownload]: xref:Unity.Cloud.Gltfast.Loading.IDownload
[IInstantiatorGeneric]: xref:Unity.Cloud.Gltfast.IInstantiator`1
[IMaterialGenerator]: xref:Unity.Cloud.Gltfast.Materials.IMaterialGenerator
[ImportSettings]: xref:Unity.Cloud.Gltfast.ImportSettings
[InstantiationSettings]: xref:Unity.Cloud.Gltfast.InstantiationSettings
[Khronos]: https://www.khronos.org
[LogMessages]: xref:Unity.Cloud.Gltfast.Logging.LogMessages
[NativeArray]: xref:Unity.Collections.NativeArray`1
[NativeArrayReadOnly]: xref:Unity.Collections.NativeArray`1.ReadOnly
[GameObjectSceneInstance]: xref:Unity.Cloud.Gltfast.GameObjectSceneInstance
[SceneObjectCreation]: xref:Unity.Cloud.Gltfast.SceneObjectCreation
[Stream]: xref:System.IO.Stream
[Unity]: https://unity.com
