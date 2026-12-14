namespace VideoPlayerPro.Patterns.FactoryMethods;

internal class FfmpegProcessDefinition : ProcessDefinitionAbstract
{
    public override ProcessStartInfo Create()
    {
        return new ProcessStartInfo
        {
            FileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tools", "ffmpeg.exe"),
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
    }
}
