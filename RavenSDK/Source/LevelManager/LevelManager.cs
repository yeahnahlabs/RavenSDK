using System.Collections.Generic;
using RavenSDK;
using RavenSDK.Debug;
using RavenSDK.GUI;


namespace RavenSDK.Levels;

public class LevelManager : Singleton<LevelManager>
{
    /// <summary>
    /// List of all the levels that are active
    /// </summary>
    private List<Level> levels = new List<Level>();
    private List<GUILevel> guis = new List<GUILevel>();
    public bool DisableSingleLevelOnly { get; set; } = false;

    public Level FocusedLevel { get; private set; } = null;

    public event Action<Level> levelLoaded;
    public event Action<Level> levelUnloaded;

    public void Initialize()
    {
        Engine engine = Engine.Instance;
        if (engine != null)
        {
            engine.updating += OnUpdate;
            engine.fixedUpdating += OnFixedUpdate;
            engine.lateUpdating += OnLateUpdate;
            engine.rendering += OnRender;
            engine.drawing += OnDraw;
            engine.guiCalled += OnGUI;
            engine.exiting += ClearEvents;
        }
    }

    private void OnUpdate(float deltaTime)
    {
        if (levels.Count > 0)
        {
            foreach(Level level in levels.ToList())
            {
                if (!level.HasStarted)
                    level.OnStart();
                
                level.OnUpdate(deltaTime);
            }
        }


        // TODO: Maybe found a better way to handle this
        // TODO: We dont want to keep updating obecjts that start
        if (guis.Count > 0)
        {
            foreach(GUILevel gui in guis.ToList())
            {
                if (!gui.HasStarted)
                    gui.OnStart();
            }
        }
    }

    private void OnFixedUpdate(float deltaTime, float fixedStep)
    {
        if (levels.Count > 0)
        {
            foreach(Level level in levels.ToList())
            {
                if(level.HasStarted)
                    level.OnFixedUpdate(deltaTime, fixedStep);
            }
        }
    }

    private void OnLateUpdate(float deltaTime)
    {
        if (levels.Count > 0)
        {
            foreach(Level level in levels.ToList())
            {
                if(level.HasStarted)
                    level.OnLateUpdate(deltaTime);
            }
        }
    }

    private void OnRender()
    {
        if (levels.Count > 0)
        {
            foreach(Level level in levels.ToList())
            {
                if (level.HasStarted)
                    level.OnRender();
            }
        }
    }   

    private void OnDraw()
    {
        if (levels.Count > 0)
        {
            foreach(Level level in levels.ToList())
            {
                if (level.HasStarted)
                    level.OnDraw();
            }
        }
    }

    private void OnGUI()
    {
        if (guis.Count > 0)
        {
            foreach(GUILevel gui in guis.ToList())
            {
                if(gui.HasStarted)
                    gui.OnGUI();
            }
        }
    }


    public bool LoadLevel(Level level)
    {
        
        if (!DisableSingleLevelOnly && HasLevelLoaded(level.GetType()))
        {
            Logger.Log(this, "Cannot load a level type multiple times", Logger.LogTypeEnum.Error);
            return false;
        }

        if (level is GUILevel gui)
        {
            guis.Add(gui);
        }
        else
        {
            bool isFocus = levels.Count == 0;
            levels.Add(level);
            if (isFocus)
                FocusedLevel = level;
        }
        
        
        ((IExecutable)level).Initialize();
        levelLoaded?.Invoke(level);
        return true;
    }

    public T LoadLevel<T>() where T : Level, new()
    {
        // Handle multi loading
        if (!DisableSingleLevelOnly && HasLevelLoaded(typeof(T)))
        {
            Logger.Log(this, "Cannot load a level type multiple times", Logger.LogTypeEnum.Error);
            return null;
        }

        // Create the target level
        T target = new T();
        
        
        // Add its scene list
        if (target is GUILevel gui)
        {
            guis.Add(gui);
        }
        else
        {
            bool isFocus = levels.Count == 0;
            levels.Add(target);
            if (isFocus)
                FocusedLevel = target;
        }
        
        // Initialize
        ((IExecutable)target).Initialize();
        levelLoaded?.Invoke(target);
        return target;
    }

    public bool UnloadLevel(Level level)
    {
        if (HasLevelLoaded(level))
        {
            if (level is GUILevel gui)
            {
                guis.Remove(gui);
            }
            else
            {
                if (level == FocusedLevel)
                    FocusedLevel = null;
                
                levels.Remove(level);

                if (levels.Count > 0)
                    FocusedLevel = levels[0];
            }
            
            ((IExecutable)level).OnDestroy();
            levelUnloaded?.Invoke(level);
            return true;
        }

        Logger.Log(this, "Failed to locate level, check that it is loaded", Logger.LogTypeEnum.Warning);
        return false;
    }

    public bool UnloadLevel<T>() where T : Level
    {
        Level? target = GetLevel<T>();
        if (target != null)
        {
            
            if (target is GUILevel gui)
                guis.Remove(gui);
            else
                levels.Remove(target);
            
            
            ((IExecutable)target).OnDestroy();
            levelUnloaded?.Invoke(target);
            return true;
        }
        
        Logger.Log(this, "Failed to locate level, check that it is loaded", Logger.LogTypeEnum.Warning);
        return false;
    }

    public T? GetLevel<T>() where T : Level
    {
        if (levels.Count > 0)
        {
            foreach(Level level in levels)
                if (level is T target)
                    return target;
        }

        if (guis.Count > 0)
        {
            foreach(GUILevel gui in guis)
                if (gui is T target)
                    return target;
        }

        return null;
    }

    public Level? GetLevel(System.Type type)
    {
        if (levels.Count > 0)
        {
            foreach(Level level in levels)
            {
                if (level.GetType() == type)
                    return level;
            }
        }

        return null;
    }

    public bool HasLevelLoaded<T>() where T : Level
    {
        Level level = GetLevel<T>();
        return level != null;
    }

    public bool HasLevelLoaded(System.Type type)
    {
        Level level = GetLevel(type);
        return level != null;
    }

    public bool HasLevelLoaded(Level level)
        => levels.Contains(level);

    public void ClearEvents()
    {
        Engine engine = Engine.Instance;
        if (engine != null)
        {
            engine.updating -= OnUpdate;
            engine.fixedUpdating -= OnFixedUpdate;
            engine.lateUpdating -= OnLateUpdate;
            engine.rendering -= OnRender;
            engine.drawing -= OnDraw;
            engine.exiting -= ClearEvents;
        }
    }
}