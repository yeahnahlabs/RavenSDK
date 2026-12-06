using System.Collections.Generic;
using RavenSDK;
using RavenSDK.Source;


namespace RavenSDK;

public class MeshRenderer : Component, IExecutable
{
    
    /// <summary>
    /// Reference to mesh asset to render
    /// </summary>
    public MeshAsset Mesh { get; set; }

    public Color Tint { get; set; } = Color.White;

    public void OnRender()
    {
        if (Mesh != null && Mesh.IsValid())
        {
            Raven.RenderMesh(Mesh, Transform, Tint);
        }
    }
}