namespace VideoPlayerPro.Patterns.FactoryMethod;

internal abstract class Creator
{
    public abstract Process GetProcess(string filePath, double time);
}