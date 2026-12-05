using System.Collections.Generic;
using RavenSDK.Debug;
using RavenSDK;


namespace RavenSDK.Levels
{
    public class Level : IExecutable
    {
        private HashSet<GameObject> levelObjects = new HashSet<GameObject>();

        public bool HasStarted { get; private set; } = false;

        public virtual void OnStart()
        {
            HasStarted = true;
        }

        public virtual void OnUpdate(float deltaTime)
        {
            if (levelObjects.Count > 0)
            {
                foreach(GameObject obj in levelObjects)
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
                foreach(GameObject go in levelObjects)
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
                foreach(GameObject go in levelObjects)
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
                foreach(GameObject go in levelObjects)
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
                foreach(GameObject go in levelObjects)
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
    }
}