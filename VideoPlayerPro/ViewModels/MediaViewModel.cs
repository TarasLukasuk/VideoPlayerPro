using System.Windows.Media;

namespace VideoPlayerPro.ViewModels
{
    public sealed class MediaViewModel : ViewModelBase, IDisposable
    {
        private readonly VlcPlayerService _vlcPlayerService;
        private readonly PreviewGeneratorService _previewGeneratorService;
        private double _durationVideo;
        private double _currentTime;

        private string _videoName;

        private ImageSource? _previewVideo;

        public MediaViewModel(VlcPlayerService vlcPlayerService, PreviewGeneratorService previewGeneratorService)
        {
            _vlcPlayerService = vlcPlayerService;
            _previewGeneratorService = previewGeneratorService;

            _vlcPlayerService.MediaPlayer.LengthChanged += OnLengthChanged;
            _vlcPlayerService.MediaPlayer.TimeChanged += OnTimeChanged;
            _vlcPlayerService.VideoNameChanged += OnVideoNameChanged;

            DurationVideo = Math.Max(0L, _vlcPlayerService.GetDuration());
            CurrentTime = Math.Max(0L, _vlcPlayerService.MediaPlayer.Time);
        }

        public double DurationVideo
        {
            get => _durationVideo;
            private set => SetProperty(ref _durationVideo, value);
        }

        public double CurrentTime
        {
            get => _currentTime;
            private set => SetProperty(ref _currentTime, value);
        }

        public string VideoName
        {
            get => _videoName;
            private set => SetProperty(ref _videoName, value);
        }

        public ImageSource? PreviewVideo
        {
            get => _previewVideo;
            set => SetProperty(ref _previewVideo, value);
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

        public void Seek(double time)
        {
            _vlcPlayerService.Seek(time);
        }

        public async Task UpdatePreviewAsync(double time)
        {
            try
            {
                // TODO: Implement convert byte[] to ImageSource
            }
            catch (Exception)
            {
                // Handle the exception appropriately
            }

        }

        public void Dispose()
        {
            _vlcPlayerService.MediaPlayer.LengthChanged -= OnLengthChanged;
            _vlcPlayerService.MediaPlayer.TimeChanged -= OnTimeChanged;
            _vlcPlayerService.VideoNameChanged -= OnVideoNameChanged;
        }
    }
}