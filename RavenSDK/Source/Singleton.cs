
namespace RavenSDK;


public class Singleton<T>
{
    public static T Instance { get; private set; }
    
    
    public Singleton()
    {
        if (Instance == null)
        {
            if (this is T target)
                Instance = target;
        }
    }
}