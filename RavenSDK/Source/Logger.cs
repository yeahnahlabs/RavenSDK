namespace RavenSDK.Debug;


public static class Logger
{

    public enum LogTypeEnum
    {
        Info,
        Warning,
        Error,
        Success
    }

    public static event Action<string> infoLogged;
    public static event Action<string> warningLogged;
    public static event Action<string> errorLogged;
    public static event Action<string> successLogged;

    public static void Log(object what, LogTypeEnum logType)
    {
        switch(logType)
        {
            case LogTypeEnum.Info:
                LogInfo(what);
                break;
            case LogTypeEnum.Warning:
                LogWarning(what);
                break;
            case LogTypeEnum.Error:
                LogError(what);
                break;
            case LogTypeEnum.Success:
                LogSuccess(what);
                break;
            default:
                LogInfo(what);
                break;
        }
    }

    public static void Log(object caller, object? what, LogTypeEnum logType)
    {
        string message = $"{caller.GetType().Name} -> {(what == null ? "null" : what.ToString())}";
        switch(logType)
        {
            case LogTypeEnum.Info:
                LogInfo(message);
                break;
            case LogTypeEnum.Warning:
                LogWarning(message);
                break;
            case LogTypeEnum.Error:
                LogError(message);
                break;
            case LogTypeEnum.Success:
                LogSuccess(message);
                break;
            default:
                LogInfo(message);
                break;
        }
    }

    public static void Log(object caller, string funcName, object? what, LogTypeEnum logType)
    {
        string message = $"{caller.GetType().Name}:{funcName} -> {(what == null ? "null" : what.ToString())}";
        switch(logType)
        {
            case LogTypeEnum.Info:
                LogInfo(message);
                break;
            case LogTypeEnum.Warning:
                LogWarning(message);
                break;
            case LogTypeEnum.Error:
                LogError(message);
                break;
            case LogTypeEnum.Success:
                LogSuccess(message);
                break;
        }
    }


    public static void LogInfo(object? what)
    {
        string msg = $"[INFO]: {(what == null ? "null" : what.ToString())}";
        infoLogged?.Invoke(msg);
    }

    public static void LogWarning(object? what)
    {
        string message =$"[WARNING]: {(what == null ? "null" : what.ToString())}";
        warningLogged?.Invoke(message);
    }

    public static void LogError(object? what)
    {
        string message = $"[ERROR]: {(what == null ? "null" : what.ToString())}";
        errorLogged?.Invoke(message);
    }

    public static void LogSuccess(object? what)
    {
        string message = $"[SUCCESS]: {(what == null ? "null" : what.ToString())}";
        successLogged?.Invoke(message);
    }
}