using System.Collections.Generic;

namespace RavenSDK;

public interface IExecutable
{

    public virtual void Initialize()
    {
        
    }

    public virtual void OnStart()
    {
        
    }

    public virtual void OnUpdate(float deltaTime)
    {
        
    }

    public virtual void OnFixedUpdate(float deltaTime, float fixedStep)
    {
        
    }

    public virtual void OnLateUpdate(float deltaTime)
    {
        
    }

    public virtual void OnDraw()
    {
        
    }

    public virtual void OnRender()
    {
        
    }

    public virtual void OnDestroy()
    {
        
    }
}