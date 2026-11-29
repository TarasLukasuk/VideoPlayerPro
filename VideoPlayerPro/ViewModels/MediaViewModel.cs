public sealed class MediaViewModel : ViewModelBase, IDisposable
{
    private readonly VlcPlayerService _vlcPlayerService;

    private long _durationVideo;

    public long DurationVideo
    {
        get => _durationVideo;
        private set => SetProperty(ref _durationVideo, value);
    }

    public MediaViewModel(VlcPlayerService vlcPlayerService)
    {
        _vlcPlayerService = vlcPlayerService;

        _vlcPlayerService.MediaPlayer.LengthChanged += OnLengthChanged;

        DurationVideo = _vlcPlayerService.GetDuration();
    }

    private void OnLengthChanged(object? sender, MediaPlayerLengthChangedEventArgs e)
    {
        Application.Current.Dispatcher.InvokeAsync(() =>
        {
            DurationVideo = Math.Max(0L, e.Length);
        });
    }

    public void Dispose()
    {
        _vlcPlayerService.MediaPlayer.LengthChanged -= OnLengthChanged;
    }
}