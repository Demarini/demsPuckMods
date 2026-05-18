using System;

namespace SceneryChanger.PublicAPI
{
    /// <summary>
    /// Public DTO describing a scenery asset folder discovered on disk.
    /// Reflection-friendly: pure data, no behavior, properties only.
    /// External callers should treat this as opaque and pass it back into <see cref="SceneryLoaderAPI"/>.
    /// </summary>
    [Serializable]
    public sealed class SceneInfo
    {
        public string FolderPath { get; set; }
        public string BundleName { get; set; }
        public string DisplayName { get; set; }
        public bool IsEncrypted { get; set; }

        public override string ToString()
        {
            return string.Format("SceneInfo(DisplayName='{0}', Bundle='{1}', Folder='{2}', Enc={3})",
                DisplayName, BundleName, FolderPath, IsEncrypted);
        }
    }
}
