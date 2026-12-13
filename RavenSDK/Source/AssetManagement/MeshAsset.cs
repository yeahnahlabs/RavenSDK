using System.Collections.Generic;
using System.Linq;
using RavenSDK.Debug;
using RavenSDK;


namespace RavenSDK.Source
{
    public class MeshAsset : Asset
    {
        public Raylib_cs.Model ModelAsset { get; private set; }
        
        
        public MeshAsset(string id, string path) : base(id, path)
        {
            
        }
        public MeshAsset(string id, string path, string name) : base(id, path, name)
        {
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