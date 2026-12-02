namespace VideoPlayerPro.ViewModels
{
    public sealed class MediaViewModel : ViewModelBase, IDisposable
    {
        private readonly VlcPlayerService _vlcPlayerService;

        private long _durationVideo;
        private long _currentTime;

        private string _videoName;

        public long DurationVideo
        {
            get => _durationVideo;
            private set => SetProperty(ref _durationVideo, value);
        }

        public long CurrentTime
        {
            get => _currentTime;
            private set => SetProperty(ref _currentTime, value);
        }

        public string VideoName
        {
            get => _videoName;
            private set => SetProperty(ref _videoName, value);
        }

        public MediaViewModel(VlcPlayerService vlcPlayerService)
        {
            _vlcPlayerService = vlcPlayerService;

            _vlcPlayerService.MediaPlayer.LengthChanged += OnLengthChanged;
            _vlcPlayerService.MediaPlayer.TimeChanged += OnTimeChanged;
            _vlcPlayerService.VideoNameChanged += OnVideoNameChanged;

            DurationVideo = Math.Max(0L, _vlcPlayerService.GetDuration());
            CurrentTime = Math.Max(0L, _vlcPlayerService.MediaPlayer.Time);
        }

        private void OnVideoNameChanged(object? sender, string videoName)
        {
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                VideoName = videoName;
            });
        }

        private void OnLengthChanged(object? sender, MediaPlayerLengthChangedEventArgs e)
        {
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                DurationVideo = Math.Max(0L, e.Length);
            });
        }

        private void OnTimeChanged(object? sender, MediaPlayerTimeChangedEventArgs e)
        {
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                CurrentTime = Math.Max(0L, e.Time);
            });
        }

        public void Seek(long time)
        {
            _vlcPlayerService.Seek(time);
        }

        public void SeekForward()
        {
            _vlcPlayerService.SeekRelative(10_000);
        }

        public void SeekBackward()
        {
            _vlcPlayerService.SeekRelative(-10_000);
        }

        public void Dispose()
        {
            _vlcPlayerService.MediaPlayer.LengthChanged -= OnLengthChanged;
            _vlcPlayerService.MediaPlayer.TimeChanged -= OnTimeChanged;
            _vlcPlayerService.VideoNameChanged -= OnVideoNameChanged;
        }
    }
}