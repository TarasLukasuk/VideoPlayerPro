namespace VideoPlayerPro.Service;

public sealed class VlcPlayerService : IDisposable
{
    private readonly LibVLC _libVlc;

    public MediaPlayer MediaPlayer { get; }
    public string VideoName { get; private set; } = string.Empty;

    public event EventHandler<string>? VideoNameChanged;

    public VlcPlayerService()
    {
        Core.Initialize();

        _libVlc = new LibVLC();
        MediaPlayer = new MediaPlayer(_libVlc);
        
    }

    public void OpenFile(string filePath)
    {
        using var media = new Media(_libVlc, filePath, FromType.FromPath);
        MediaPlayer.Play(media);

        VideoName = Path.GetFileNameWithoutExtension(filePath);

        VideoNameChanged?.Invoke(this, VideoName);
    }

    public long GetDuration()
    {
        return Math.Max(0L, MediaPlayer.Length);
    }

    public void Seek(long time)
    {
        if (!MediaPlayer.IsSeekable)
            return;

        long duration = MediaPlayer.Length;

        if (duration <= 0)
            return;

        MediaPlayer.Time = Math.Clamp(time, 0L, duration);
    }

    public void SeekRelative(long offset)
    {
        Seek(MediaPlayer.Time + offset);
    }

    public void Dispose()
    {
        MediaPlayer.Dispose();
        _libVlc.Dispose();
    }
}