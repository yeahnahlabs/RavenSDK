using System.Collections.Generic;
using RavenSDK.Debug;
using RavenSDK.Levels;
using RavenSDK.RML;

namespace RavenSDK;


public class GameObject : IExecutable
{
    /// <summary>
    /// The ID of the game object
    /// </summary>
    [Export]
    public string  ObjectId { get; }
    
    /// <summary>
    /// The name of the game object
    /// </summary>
    [Export]
    public string Name { get; set; }

    #region Game State

    [Export]
    public bool IsActive { get; protected set; } = true;
    public bool HasStarted { get; private set; }
    public bool HasInitialized { get; private set; }
    
    
    #endregion
    
    #region Hierarchy Values
    
    /// <summary>
    /// Game object this is a child of
    /// </summary>
    [Export]
    public GameObject? Parent { get; protected set; }
    
    /// <summary>
    /// List of all the child game objects
    /// </summary>
    private HashSet<GameObject> children = new HashSet<GameObject>();
    
    /// <summary>
    /// Getter for the children
    /// </summary>
    [Export]
    public GameObject[] Children => children.ToArray();
    
    #endregion
    
    #region Components Values

    private HashSet<Component> components = new HashSet<Component>();
    public TransformComponent Transform { get; private set; }
    
    #endregion

    /// <summary>
    /// Reference to the level this object is in
    /// </summary>
    public Level LevelOwner { get; private set; }
    
    public GameObject(string name = "GameObject")
    {
        ObjectId = Guid.NewGuid().ToString();
        Name = name;
    }

    public GameObject(string id, string name)
    {
        ObjectId = id;
        Name = name;
    }

    public virtual void Initialize()
    {
        
        HasInitialized = true;
        Transform = AddComponent<TransformComponent>();
    }

    public virtual void OnStart()
    {
        HasStarted = true;
    }

    public virtual void OnUpdate(float deltaTime)
    {
        UpdateComponents(deltaTime);
    }

    public virtual void OnFixedUpdate(float deltaTime, float fixedStep)
    {
        FixedUpdateComponents(deltaTime, fixedStep);
    }

    public virtual void OnLateUpdate(float deltaTime)
    {
        LateUpdateComponents(deltaTime);
    }

    public virtual void OnRender()
    {
        RenderComponents();
    }

    public virtual void OnDraw()
    {
        DrawComponents();
    }

    #region Components

    /// <summary>
    /// Adds the given component to this game object
    /// </summary>
    /// <param name="component">The component to add</param>
    /// <returns>True if the component was added</returns>
    public bool AddComponent(Component component)
    {
        if (components.Add(component))
        {
            if (!component.HasInitialized)
            {
                component.SetOwner(this);
                component.Initialize();
            }

            if (!component.Enabled)
                component.Enable();

            return true;
        }

        return false;
    }

    /// <summary>
    /// Creates and adds component of the given type
    /// </summary>
    /// <typeparam name="T">The type of component to create & add</typeparam>
    /// <returns>The created component, otherwise null
    /// </returns>
    public T AddComponent<T>() where T : Component, new()
    {
        T component = new T();
        if (components.Add(component))
        {
            component.SetOwner(this);
            component.Initialize();
            component.Enable();
            return component;
        }

        return null;
    }
    
    /// <summary>
    /// Removes the given component from this game object
    /// and destroys if flagged
    /// </summary>
    /// <param name="component">The component to remove</param>
    /// <param name="destroy">True to destroy the game object, 0therwise false</param>
    /// <returns>True if the component was removed, otherwise false</returns>
    public bool RemoveComponent(Component component, bool destroy = true)
    {
        if (components.Remove(component))
        {
            component.Disable();
            if (destroy)
                ((IExecutable)component).OnDestroy();

            return true;
        }

        return false;
    }


    /// <summary>
    /// Finds and removes the first component of the given type
    /// </summary>
    /// <param name="destroy">True to destroy the component</param>
    /// <typeparam name="T">The type of component to remove</typeparam>
    /// <returns>True if the component was removed, otherwise false</returns>
    public bool RemoveComponent<T>(bool destroy = true) where T : Component
    {
        T target = GetComponent<T>();
        if (target != null && components.Remove(target))
        {
            target.Disable();
            if(destroy)
                ((IExecutable)target).OnDestroy();

            return true;
        }

        return false;
    }

    
    /// <summary>
    /// Gets the component of the given type
    /// </summary>
    /// <typeparam name="T">Type of component to get</typeparam>
    /// <returns></returns>
    public T? GetComponent<T>() where T : Component
    {
        if (components.Count > 0)
        {
            foreach(Component comp in components)
            {
                if (comp is T target)
                    return target;
            }
        }

        return null;
    }

    private void UpdateComponents(float dt)
    {
        if (components.Count > 0)
        {
            foreach(Component comp in components.ToList())
            {
                if (comp.Enabled && comp.HasInitialized)
                {
                    if (!comp.HasStarted)
                        comp.OnStart();

                    ((IExecutable)comp).OnUpdate(dt);
                }
            }
        }
    }

    private void FixedUpdateComponents(float dt, float fixedStep)
    {
        if (components.Count > 0)
        {
            foreach(Component comp in components.ToList())
            {
                if(comp.Enabled && comp.HasStarted)
                    ((IExecutable)comp).OnFixedUpdate(dt, fixedStep);
            }
        }
    }

    private void LateUpdateComponents(float dt)
    {
        if (components.Count > 0)
        {
            foreach(Component comp in components.ToList())
            {
                if(comp.Enabled && comp.HasStarted)
                    ((IExecutable)comp).OnLateUpdate(dt);
            }
        }
    }

    private void RenderComponents()
    {
        if (components.Count > 0)
        {
            foreach(Component comp in components.ToList())
            {
                if(comp.Enabled && comp.HasStarted)
                    ((IExecutable)comp).OnRender();
            }
        }
    }

    private void DrawComponents()
    {
        if (components.Count > 0)
        {
            foreach(Component comp in components.ToList())
            {
                if(comp.Enabled && comp.HasStarted)
                    ((IExecutable)comp).OnDraw();
            }
        }
    }
    
    #endregion

    public void SetLevelOwner(Level level)
        => LevelOwner = level;
    
    #region Hierarchy

    /// <summary>
    /// Sets the parent of this game object
    /// </summary>
    /// <param name="parent">The new parent of this GameObject</param>
    public void SetParent(GameObject? parent)
    {
        Parent?.RemoveChild(this);
        Parent = parent;
        Parent?.AddChild(this);
    }

    /// <summary>
    /// Adds the given GameObject as a child
    /// </summary>
    /// <param name="child">The child to add</param>
    protected void AddChild(GameObject child)
    {
        children.Add(child);
    }

    /// <summary>
    /// Removes the given GameObject as a child
    /// </summary>
    /// <param name="child">The child to remove</param>
    protected void RemoveChild(GameObject child)
    {
        if (children.Contains(child))
            children.Remove(child);
    }
    
    #endregion

    public virtual List<string> CreateObjectData()
    {
        string childObjects = "";
        foreach(GameObject child in children)
            childObjects += $"{child.ObjectId},";
        
        
        return new List<string>()
        {
            $"ID:{ObjectId}",
            $"Name:{Name}",
            $"Parent:{Parent.ObjectId}",
            $"Children:[{childObjects}]",
            $"IsActive:[{IsActive}",
        };
    }
}