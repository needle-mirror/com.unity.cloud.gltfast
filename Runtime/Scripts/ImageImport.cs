// SPDX-FileCopyrightText: 2023 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Unity.Cloud.Gltfast.Addons;
using Unity.Cloud.Gltfast.Loading;
using Unity.Cloud.Gltfast.Logging;
using UnityEngine;

namespace Unity.Cloud.Gltfast
{
    static class ImageImport
    {
        internal static async Task<ImageResult> LoadImageAsync(
            ImportContext context,
            ImportSettings settings,
            int imageIndex,
            ImageLoadSettings loadSettings,
            Task<IReadOnlyDisposableData> dataTask,
            ImportAddonInstanceCollection addons,
            CancellationToken cancellationToken
            )
        {
            using var data = await dataTask;
            if (data == null)
            {
                return ImageResult.Null;
            }

            await context.Deferrer.YieldAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequestedWithTracking();

            var addonTask = addons
                ?.First<ITextureImageLoader>(addon => addon.IsAbleToLoad(data.Data.AsReadOnlySpan()))
                ?.LoadImageGovernedAsync(context, data.Data, loadSettings, cancellationToken);
            if (addonTask != null)
            {
                return await addonTask;
            }

            if (ImageFormatDetection.IsPngOrJpeg(data.Data.AsReadOnlySpan()))
            {
#if UNITY_IMAGECONVERSION
                return await ImageConversionImageLoader.LoadAsync(
                    context, settings, data.Data, loadSettings.Linear, loadSettings.Readable, cancellationToken);
#else
                context.Logger?.Error(LogCode.ImageConversionNotEnabled);
                return ImageResult.Null;
#endif
            }

            if (ImageFormatDetection.IsKtx(data.Data.AsReadOnlySpan()))
            {
#if KTX_IS_RECENT
                // KTX for Unity creates the texture after its own awaits, so it is governed like an add-on.
                Task<ImageResult> task;
                using (context.ExtensionContext.Install(cancellationToken))
                {
                    task = KtxImageLoader.LoadAsync(
                        context, settings, data.Data, loadSettings.Linear, loadSettings.Readable, cancellationToken);
                }

                return await task;
#else
                context.Logger?.Error(
                    LogCode.PackageMissing, "KTX for Unity", ExtensionName.TextureBasisUniversal);
                return ImageResult.Null;
#endif // KTX_IS_RECENT
            }

            if (ImageFormatDetection.IsWebP(data.Data.AsReadOnlySpan()))
            {
                context.Logger?.Error(
                    LogCode.ImageFormatUnsupported,
                    imageIndex.ToString(),
                    nameof(ImageFormat.WebP)
                    );
                return ImageResult.Null;
            }

            context.Logger?.Error(
                LogCode.ImageFormatUnknown,
                imageIndex.ToString());
            return ImageResult.Null;
        }

        internal static async Task<ImageResult> LoadImageAsync(
            ImportContext context,
            Task<IReadOnlyDisposableData> dataTask,
            ImageLoadSettings loadSettings,
            CancellationToken cancellationToken,
            ITextureImageLoader loader
        )
        {
            using var data = await dataTask;
            if (data == null || !data.Data.IsCreated || data.Data.Length == 0)
            {
                return ImageResult.Null;
            }
            await context.Deferrer.YieldAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequestedWithTracking();

            return await loader.LoadImageGovernedAsync(context, data.Data, loadSettings, cancellationToken);
        }

        internal static async ValueTask<IReadOnlyDisposableData> LoadDataAsync(
            ImportContext context,
            Uri uri,
            CancellationToken cancellationToken
        )
        {
            var download = await context.DownloadProvider.RequestAsync(uri);
            if (download == null)
            {
                context.Logger?.Error(LogCode.TextureDownloadFailed, "?", uri.ToString());
                return null;
            }

            if (cancellationToken.IsCancellationRequested)
            {
                download.Dispose();
                return null;
            }

            if (download.Success)
            {
                return new ReadOnlyData(download.Data, download);
            }

            context.Logger?.Error(LogCode.TextureDownloadFailed, download.Error, uri.ToString());
            download.Dispose();
            return null;
        }
    }
}
