// SPDX-FileCopyrightText: 2026 Unity Technologies and the glTFast authors
// SPDX-License-Identifier: Apache-2.0

using Unity.Cloud.Gltfast.Loading;
using Unity.Cloud.Gltfast.Logging;
using UnityEngine;

namespace Unity.Cloud.Gltfast
{
    /// <summary>
    /// Contains cross-cutting settings and services of a glTF import instance.
    /// </summary>
    readonly struct ImportContext
    {
        public ImportContext(IDownloadProvider downloadProvider, ICodeLogger logger, Deferrer deferrer)
        {
            DownloadProvider = downloadProvider;
            Logger = logger;
            Deferrer = deferrer;
            ExtensionContext = new DeferringSynchronizationContext(deferrer);
        }

        /// <summary>DownloadProvider used by this glTF import instance.</summary>
        public IDownloadProvider DownloadProvider { get; }

        /// <summary>Logger used by this glTF import instance.</summary>
        public ICodeLogger Logger { get; }

        /// <summary>Defers this glTF import instance's own main-thread work.</summary>
        public Deferrer Deferrer { get; }

        /// <summary>
        /// Governs where continuations of add-on code resume. Invoke add-ons through <see cref="AddonInvocation"/>.
        /// </summary>
        public DeferringSynchronizationContext ExtensionContext { get; }
    }
}
