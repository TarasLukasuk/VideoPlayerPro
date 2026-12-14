using System.Windows.Media;

namespace VideoPlayerPro.Services;

public sealed class VlcPlayerService : IDisposable
{    private readonly LibVLC _libVlc;

    public LibVLCSharp.Shared.MediaPlayer MediaPlayer { get; }
    public string GetPath { get; private set; } = string.Empty;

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

        VideoNameChanged?.Invoke(this, Path.GetFileNameWithoutExtension(filePath));
        GetPath = filePath;
    }

    public double GetDuration()
    {
        return Math.Max(0.0, MediaPlayer.Length);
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