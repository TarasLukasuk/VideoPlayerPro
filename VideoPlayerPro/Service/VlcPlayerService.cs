using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace VideoPlayerPro.Service;

public sealed class VlcPlayerService : IDisposable
{
    private readonly LibVLC _libVlc;

    public LibVLCSharp.Shared.MediaPlayer MediaPlayer { get; }

    public readonly string ffmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tools", "ffmpeg.exe");
    private string _filePath = string.Empty;
    public string VideoName { get; private set; } = string.Empty;
    public event EventHandler<string>? VideoNameChanged;

    public VlcPlayerService()
    {
        Core.Initialize();

        _libVlc = new LibVLC();
        MediaPlayer = new LibVLCSharp.Shared.MediaPlayer(_libVlc);
        
    }

    public void OpenFile(string filePath)
    {
        using var media = new Media(_libVlc, filePath, FromType.FromPath);
        MediaPlayer.Play(media);

        _filePath = filePath;

        VideoName = Path.GetFileNameWithoutExtension(filePath);
        VideoNameChanged?.Invoke(this, VideoName);
    }

    public double GetDuration()
    {
        return Math.Max(0.0, MediaPlayer.Length);
    }

    public async Task<ImageSource?> GetPreviewAsync(double timeInMilliseconds, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var filePath = _filePath;

        if (!double.IsFinite(timeInMilliseconds) || timeInMilliseconds < 0 || string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return null;
        }

        if (!File.Exists(ffmpegPath))
        {
            throw new FileNotFoundException("FFmpeg executable not found.", ffmpegPath);
        }

        double timeInSeconds = timeInMilliseconds / 1000.0;

        var startInfo = new ProcessStartInfo
        {
            FileName = ffmpegPath,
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
        "-ss", timeInSeconds.ToString(CultureInfo.InvariantCulture),
        "-i", filePath,
        "-map", "0:V:0",
        "-frames:v", "1",
        "-vf", "scale=320:180:force_original_aspect_ratio=decrease",
        "-c:v", "mjpeg",
        "-q:v", "3",
        "-f", "image2pipe",
        "pipe:1"
    };

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = new Process
        {
            StartInfo = startInfo
        };

        if (!process.Start())
        {
            throw new InvalidOperationException($"Failed to start FFmpeg.");
        }

        using var registration = cancellationToken.Register(() =>
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }
            }
            catch (InvalidOperationException)
            {
                // Process has already exited.
            }
            catch (Win32Exception ex)
            {
                Debug.WriteLine(ex);
            }
        });

        using var memoryStream = new MemoryStream();

        var errorTask = process.StandardError.ReadToEndAsync();

        var outputTask = process.StandardOutput.BaseStream.CopyToAsync(memoryStream, cancellationToken);

        await Task.WhenAll(outputTask, errorTask, process.WaitForExitAsync(cancellationToken)).ConfigureAwait(false);

        cancellationToken.ThrowIfCancellationRequested();

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"FFmpeg error: {await errorTask.ConfigureAwait(false)}");
        }

        if (memoryStream.Length == 0)
        {
            Debug.WriteLine($"FFmpeg returned no frame at {timeInSeconds:F3}s.");

            return null;
        }

        memoryStream.Position = 0;

        var bitmap = new BitmapImage();

        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.StreamSource = memoryStream;
        bitmap.EndInit();
        bitmap.Freeze();

        return bitmap;
    }

    public void Seek(double time)
    {
        if (!MediaPlayer.IsSeekable)
            return;

        double duration = MediaPlayer.Length;

        if (duration <= 0)
            return;

        MediaPlayer.Time = (long)Math.Clamp(time, 0.0, duration);
    }

    public void Dispose()
    {
        MediaPlayer.Dispose();
        _libVlc.Dispose();
    }
}