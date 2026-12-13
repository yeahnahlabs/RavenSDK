using System.Collections.Generic;
using RavenSDK;
using RavenSDK.Source;


namespace RavenSDK
{
    public class RenderManager
    {
        private Dictionary<ShaderAsset, List<MeshRenderer>> batchedShaders = new Dictionary<ShaderAsset, List<MeshRenderer>>();
        private HashSet<MeshRenderer> nonBatchedRenderers = new HashSet<MeshRenderer>();

        public event Action<ShaderAsset, MeshRenderer> addedToBatch;
        public event Action<ShaderAsset, MeshRenderer> removedFromBatch;
        public event Action<ShaderAsset, ShaderAsset, MeshRenderer> rendererChangedBatch;

        
        /// <summary>
        /// Adds a mesh render to a batch
        /// </summary>
        /// <param name="meshRenderer">The mesh renderer to add</param>
        public void AddMeshRenderer(MeshRenderer meshRenderer)
        {
            if (meshRenderer.Shader == null)
            {
                nonBatchedRenderers.Add(meshRenderer);
                addedToBatch?.Invoke(meshRenderer.Shader, meshRenderer);
                return;
            }

            if (batchedShaders.ContainsKey(meshRenderer.Shader))
            {
                List<MeshRenderer> renderers = batchedShaders[meshRenderer.Shader];
                if (!renderers.Contains(meshRenderer))
                {
                    batchedShaders[meshRenderer.Shader].Add(meshRenderer);
                    addedToBatch?.Invoke(meshRenderer.Shader, meshRenderer);
                }
            }
            else
            {
                batchedShaders.Add(meshRenderer.Shader, new List<MeshRenderer>{meshRenderer});
                addedToBatch?.Invoke(meshRenderer.Shader, meshRenderer);
            }
        }

        
        /// <summary>
        /// Removed the mesh from the render
        /// </summary>
        /// <param name="meshRenderer">Mesh to render</param>
        public void RemoveMeshRenderer(MeshRenderer meshRenderer)
        {
            if (meshRenderer.Shader == null && nonBatchedRenderers.Contains(meshRenderer))
            {
                nonBatchedRenderers.Remove(meshRenderer);
                removedFromBatch?.Invoke(meshRenderer.Shader, meshRenderer);
                return;
            }


            if (batchedShaders.ContainsKey(meshRenderer.Shader))
            {
                List<MeshRenderer> renderers = batchedShaders[meshRenderer.Shader];
                if (renderers.Contains(meshRenderer))
                {
                    batchedShaders[meshRenderer.Shader].Remove(meshRenderer);
                    removedFromBatch?.Invoke(meshRenderer.Shader, meshRenderer);
                }
            }
        }

        public void ChangeShaderBatch(ShaderAsset fromShader, MeshRenderer meshRenderer)
        {
            if (fromShader == null)

            {
                if(nonBatchedRenderers.Contains(meshRenderer))
                    nonBatchedRenderers.Remove(meshRenderer);
            }
            else
            {
                if (batchedShaders.ContainsKey(fromShader))
                {
                    List<MeshRenderer> renderers = batchedShaders[fromShader];
                    if (renderers.Contains(meshRenderer))
                        batchedShaders[fromShader].Remove(meshRenderer);
                }
            }

            if (meshRenderer.Shader == null)
            {
                nonBatchedRenderers.Add(meshRenderer);
            }
            else
            {
                if (batchedShaders.ContainsKey(meshRenderer.Shader))
                {
                    if(!batchedShaders[meshRenderer.Shader].Contains(meshRenderer))
                        batchedShaders[meshRenderer.Shader].Add(meshRenderer);
                }
                else
                {
                    batchedShaders.Add(meshRenderer.Shader, new List<MeshRenderer>{meshRenderer});
                }
            }
            
            rendererChangedBatch?.Invoke(fromShader, meshRenderer.Shader, meshRenderer);
            
        }
    }
}