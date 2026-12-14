namespace VideoPlayerPro.Services;

public sealed class PreviewGeneratorService
{
    private readonly FfmpegProcessDefinition _ffmpegProcessDefinition = new();

    public async Task<byte[]> GeneratePreviewAsync(string videoPath, double previewTime)
    {
        var arguments = new[]
        {
            "-hide_banner",
            "-loglevel", "error",
            "-nostdin",
            "-ss", previewTime.ToString(CultureInfo.InvariantCulture),
            "-i", videoPath,
            "-map", "0:V:0",
            "-frames:v", "1",
            "-vf", $"scale=320:-2",
            "-c:v", "png",
            "-f", "image2pipe",
            "pipe:1"
        };

        var startInfo = _ffmpegProcessDefinition.Create();

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = new Process
        {
            StartInfo = startInfo
        };

        if (!process.Start())
            throw new InvalidOperationException("Failed to start FFmpeg.");

        using var memoryStream = new MemoryStream();

        Task<string> errorTask = process.StandardError.ReadToEndAsync();
        Task copyTask = process.StandardOutput.BaseStream.CopyToAsync(memoryStream);

        await Task.WhenAll(copyTask, process.WaitForExitAsync());
        string error = await errorTask;

        if (process.ExitCode != 0)
            throw new InvalidOperationException($"FFmpeg failed with exit code {process.ExitCode}: {error}");

        if (memoryStream.Length == 0)
            throw new InvalidOperationException("FFmpeg returned an empty image.");

        return memoryStream.ToArray();
    }
}
