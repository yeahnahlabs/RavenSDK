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
    public ShaderAsset Shader { get; private set; }

    public Color Tint { get; set; } = Color.White;
    private bool hasSetShader = false;
    
    /// <summary>
    /// The RenderManager this belongs up
    /// </summary>
    protected RenderManager RenderMngr { get; private set; }

    public virtual void OnStart()
    {
        if (RenderMngr == null)
        {
            if (!hasSetShader)
            {
                if (Owner.LevelOwner != null && Owner.LevelOwner.Renderers != null)
                {
                    Owner.LevelOwner.Renderers.AddMeshRenderer(this);
                    hasSetShader = true;
                }
            }
        }
    }

    public virtual void OnRender()
    {
        if (Mesh != null && Mesh.IsValid())
        {
            Raven.RenderMesh(Mesh, Transform, Tint);
        }
    }
    


    /// <summary>
    /// Sets the loaded shader 
    /// </summary>
    /// <param name="shader"></param>
    public void SetShader(ShaderAsset shader)
    {
        if (RenderMngr != null)
        {
            if (!hasSetShader)
            {
                hasSetShader = true;
                Shader = shader;
                RenderMngr.AddMeshRenderer(this);
                return;
            }
            else
            {
                ShaderAsset last = Shader;
                Shader = shader;
                RenderMngr.ChangeShaderBatch(last, this);
            }
        }
    }
}