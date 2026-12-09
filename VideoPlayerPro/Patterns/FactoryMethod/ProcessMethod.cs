namespace VideoPlayerPro.Patterns.FactoryMethod;

internal sealed class ProcessMethod : Creator
{
    public override Process GetProcess(string filePath, double time)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tools", "ffmpeg.exe"),

            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        string[] arguments =
        {
            "-hide_banner",
            "-loglevel", "error",
            "-nostdin",
            "-ss", time.ToString(CultureInfo.InvariantCulture),
            "-i", filePath,
            "-map", "0:V:0",
            "-frames:v", "1",
            "-vf", "scale=320:-2",
            "-c:v", "png",
            "-f", "image2pipe",
            "pipe:1"
        };

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        return new Process
        {
            StartInfo = startInfo
        };
    }
}