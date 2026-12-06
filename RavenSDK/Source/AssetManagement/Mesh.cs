using System.Collections.Generic;
using System.Linq;
using RavenSDK.Debug;
using RavenSDK.Source;


namespace RavenSDK
{
    public class Mesh : Asset
    {
        public Raylib_cs.Model ModelAsset { get; private set; }
        
        
        public Mesh(string path, Raylib_cs.Model modelAsset) : base(path)
        {
            ModelAsset = modelAsset;
        }
        public Mesh(string path, string name, Raylib_cs.Model modelAsset) : base(path, name)
        {
            ModelAsset = modelAsset;
        }

        public override void Load()
        {
            ModelAsset = Raven.LoadModel(AssetPath);
            if (!IsValid())
                Logger.Log(this, $"Failed to load model asset [{AssetPath}]", Logger.LogTypeEnum.Warning);
        }
        
        /// <summary>
        /// TODO: Add Destroying asset
        /// </summary>
        public override void Unload()
        {
            if(IsValid())
                Raven.UnloadMesh(this);
        }

        public override bool IsValid()
            => ModelAsset.MeshCount > 0;
    }
}