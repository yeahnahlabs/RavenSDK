using System.Collections.Generic;
using RavenSDK.Debug;
using RavenSDK;


namespace RavenSDK.Levels
{
    public class Level : IExecutable, ILoadable
    {
        protected HashSet<GameObject> levelObjects = new HashSet<GameObject>();

        public GameObject[] LevelObjects => levelObjects.ToArray();

        public bool HasStarted { get; private set; } = false;

        /// <summary>
        /// The manager that renders the component
        /// based on the shader
        /// </summary>
        public RenderManager Renderers { get; private set; }

        public virtual void OnStart()
        {
            HasStarted = true;
        }

        public virtual void OnUpdate(float deltaTime)
        {
            if (levelObjects.Count > 0)
            {
                foreach(GameObject obj in levelObjects.ToList())
                {
                    if (obj.HasInitialized && obj.IsActive)
                    {
                        if (!obj.HasStarted)
                            obj.OnStart();
                        
                        obj.OnUpdate(deltaTime);
                    }
                }
            }
        }

        public virtual void OnFixedUpdate(float deltaTime, float fixedStep)
        {
            if (levelObjects.Count > 0)
            {
                foreach(GameObject go in levelObjects.ToList())
                {
                    if(go.IsActive && go.HasStarted)
                        go.OnFixedUpdate(deltaTime, fixedStep);
                }
            }
        }

        public virtual void OnLateUpdate(float deltaTime)
        {
            if (levelObjects.Count > 0)
            {
                foreach(GameObject go in levelObjects.ToList())
                {
                    if(go.IsActive && go.HasStarted)
                        go.OnLateUpdate(deltaTime);
                }
            }
        }

        public virtual void OnRender()
        {
            if (levelObjects.Count > 0)
            {
                foreach(GameObject go in levelObjects.ToList())
                {
                    if (go.IsActive && go.HasStarted)
                        go.OnRender();
                }
            }
        }

        public virtual void OnDraw()
        {
            if (levelObjects.Count > 0)
            {
                foreach(GameObject go in levelObjects.ToList())
                {
                    if (go.IsActive && go.HasStarted)
                        go.OnDraw();
                }
            }
        }

        /// <summary>
        /// Registers the given game object 
        /// </summary>
        /// <param name="target">The game object to register</param>
        public void RegisterGameObject(GameObject target)
        {
            if (levelObjects.Add(target))
            {
                if (!target.HasInitialized)
                    target.Initialize();

                target.SetLevelOwner(this);
            }
        }

        /// <summary>
        /// Creates the game object and adds the given components
        /// </summary>
        /// <param name="name">Name of the game object</param>
        /// <returns>The created game object</returns>
        public GameObject CreateAndRegister(string name = "GameObject")
        {
            GameObject go = new GameObject(name);
            levelObjects.Add(go);
            go.Initialize();
            go.SetLevelOwner(this);
            return go;
        }

        
        /// <summary>
        /// Creates the game object and adds the given components
        /// </summary>
        /// <param name="name">Name of the game object</param>
        /// <typeparam name="T">Type of component 1</typeparam>
        /// <returns>The created game object</returns>
        public GameObject CreateAndRegister<T>(string name = "GameObject") where T : Component, new()
        {
            GameObject go = new GameObject(name);
            levelObjects.Add(go);
            go.Initialize();
            go.SetLevelOwner(this);
            if(!go.AddComponent(new T()))
                Logger.Log(this, $"Failed to add component to game object [{go.Name}]", Logger.LogTypeEnum.Warning);
            return go;
        }

        
        /// <summary>
        /// Creates the game object and adds the given components
        /// </summary>
        /// <param name="name">Name of the game object</param>
        /// <typeparam name="T1">Type of component 1</typeparam>
        /// <typeparam name="T2">Type of component 2</typeparam>
        /// <returns>The created game object</returns>
        public GameObject CreateAndRegister<T1, T2>(string name = "GameObject") where T1 : Component, new() where T2 : Component, new()
        {
            GameObject go = new GameObject(name);
            levelObjects.Add(go);
            go.Initialize();
            go.SetLevelOwner(this);
            if(!go.AddComponent(new T1()))
                Logger.Log(this, $"Failed to add component to game object [{go.Name}]", Logger.LogTypeEnum.Warning);
            
            if(!go.AddComponent(new T2()))
                Logger.Log(this, $"Failed to add component to game object [{go.Name}]", Logger.LogTypeEnum.Warning);

            return go;
        }

        /// <summary>
        /// Creates the game object and adds the given components
        /// </summary>
        /// <param name="name">Name of the game object</param>
        /// <typeparam name="T1">Type of component 1</typeparam>
        /// <typeparam name="T2">Type of component 2</typeparam>
        /// <typeparam name="T3">Type of component 3</typeparam>
        /// <returns>The created game object</returns>
        public GameObject CreateAndRegister<T1, T2, T3>(string name = "GameObject") where T1 : Component, new() where T2 : Component, new() where T3 : Component, new()
        {
            GameObject go = new GameObject(name);
            levelObjects.Add(go);
            go.Initialize();
            go.SetLevelOwner(this);
            
            if(!go.AddComponent(new T1()))
                Logger.Log(this, $"Failed to add component to game object [{go.Name}]", Logger.LogTypeEnum.Warning);
            
            if(!go.AddComponent(new T2()))
                Logger.Log(this, $"Failed to add component to game object [{go.Name}]", Logger.LogTypeEnum.Warning);
            
            if(!go.AddComponent(new T3()))
                Logger.Log(this, $"Failed to add component to game object [{go.Name}]", Logger.LogTypeEnum.Warning);
            return go;
        }

        /// <summary>
        /// Removes the given object from the scene
        /// </summary>
        /// <param name="target">The object to remove</param>
        /// <param name="destroy">True to destroy the object, otherwise false</param>
        public void DeregisterGameObject(GameObject target, bool destroy = true)
        {
            if (levelObjects.Remove(target))
            {
                target.SetLevelOwner(null);
                if (destroy && target.HasInitialized && target.IsActive)
                    ((IExecutable)target).OnDestroy();
            }
        }

        public GameObject? FindFirstGameObjectByName(string name)
            => levelObjects.FirstOrDefault(go => go.Name == name);
        
        public GameObject[] FindGameObjectsByName(string name)
            => levelObjects.Where(go => go.Name == name).ToArray();
        
        public T? FindFirstObjectAs<T>() where T : GameObject
            => levelObjects.FirstOrDefault(go => go is T) as T;

        public T? FindFirstComponent<T>() where T : Component
        {
            foreach(GameObject go in levelObjects)
            {
                T? target = go.GetComponent<T>();
                if (target != null)
                    return target;
            }

            return null;
        }

        public T[] FindComponents<T>() where T : Component
        {
            T[] comps = new T[levelObjects.Count];
            int compCount = 0;
            foreach(GameObject go in levelObjects)
            {
                T? target = go.GetComponent<T>();
                if (target != null)
                {
                    comps[compCount] = target;
                    compCount++;
                }
            }

            T[] result = new T[compCount];
            for (int i = 0; i < compCount; ++i)
            {
                result[i] = comps[i];
            }

            return result;
        }
        public void Load()
        {
        }
        public void Unload()
        {
            
        }

        public static Level BuildLevel(string rmlFilePath)
        {
            return LevelParse.ReadLevelFile(rmlFilePath);
        }
    }
}