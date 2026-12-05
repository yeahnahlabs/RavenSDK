using System.Collections.Generic;
using RavenSDK.Debug;


namespace RavenSDK;


public class Component : IExecutable
{
    
    /// <summary>
    /// The game object this belongs to
    /// </summary>
    public GameObject Owner { get; private set; }
    public TransformComponent Transform => (Owner != null) ? Owner.Transform : null;
    
    
    #region Component States
    
    public bool HasStarted { get; private set; }
    public bool HasInitialized { get; private set; }
    public bool Enabled { get; private set; } = false;

    #endregion


    public virtual void Initialize()
    {
        HasInitialized = true;
    }

    public virtual void OnStart()
    {
        HasStarted = true;
    }

    public virtual void OnEnable()
    {
        
    }

    public virtual void OnDisable()
    {
        
    }

    public void Enable()
    {
        if (!Enabled)
        {
            Enabled = true;
            if (Owner.IsActive && Owner.IsActive)
                OnEnable();
        }
    }

    public void Disable()
    {
        if (Enabled)
        {
            Enabled = false;
            if (Owner.IsActive && Owner.IsActive)
                OnDisable();
        }
    }

    /// <summary>
    /// Sets the game object that owns this component
    /// </summary>
    /// <param name="owner">The GameObject to set as the owner</param>
    public void SetOwner(GameObject owner)
        => Owner = owner;
}