// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System.Threading;
using System.Threading.Tasks;
using Unity.Cloud.Gltfast.Addons;
using Unity.Collections;

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// Calls into asynchronous add-on code with glTFast governing where its continuations resume.
    /// </summary>
    /// <remarks>
    /// The add-on runs up to its first <c>await</c> under the import's <see cref="DeferringSynchronizationContext"/>,
    /// which its continuations capture. The returned task is awaited by the caller outside that context.
    /// </remarks>
    static class AddonInvocation
    {
        internal static Task<ImageResult> LoadImageGovernedAsync(
            this ITextureImageLoader loader,
            ImportContext context,
            NativeArray<byte>.ReadOnly data,
            ImageLoadSettings loadSettings,
            CancellationToken cancellationToken
            )
        {
            using (context.ExtensionContext.Install(cancellationToken))
                return loader.LoadImageAsync(data, loadSettings, cancellationToken);
        }

        internal static Task<bool> ConsumeBufferDataGovernedAsync(
            this IBufferDataConsumer consumer,
            ImportContext context,
            IGltfBufferData bufferData,
            CancellationToken cancellationToken
            )
        {
            using (context.ExtensionContext.Install(cancellationToken))
                return consumer.ConsumeBufferDataAsync(bufferData, cancellationToken);
        }
    }
}
