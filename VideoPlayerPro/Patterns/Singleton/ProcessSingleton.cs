namespace VideoPlayerPro.Patterns.Singleton;

internal sealed class ProcessSingleton
{
    private ProcessSingleton() { }

    private static ProcessMethod? _instance;

    public static ProcessMethod GetProcessInstance()
    {
        if (_instance == null)
        {
            _instance = new ProcessMethod();
        }

        return _instance;
    }
}
