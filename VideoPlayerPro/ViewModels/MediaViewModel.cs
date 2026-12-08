using System.Windows.Media;

namespace VideoPlayerPro.ViewModels
{
    public sealed class MediaViewModel : ViewModelBase, IDisposable
    {
        private readonly VlcPlayerService _vlcPlayerService;

        private double _durationVideo;
        private double _currentTime;
        private double _previewTime;

        private string _videoName;

        private ImageSource? _previewVideo;

        private CancellationTokenSource? _previewCts;
        private bool _disposed;

        public MediaViewModel(VlcPlayerService vlcPlayerService)
        {
            _vlcPlayerService = vlcPlayerService;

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
            if (_disposed)
                return;

            _previewCts?.Cancel();

            var cts = new CancellationTokenSource();
            _previewCts = cts;

            try
            {

                var preview = await _vlcPlayerService.GetPreviewAsync(time, cts.Token);

                if (!_disposed &&
                    !cts.IsCancellationRequested &&
                    ReferenceEquals(_previewCts, cts))
                {
                    PreviewVideo = preview;
                }
            }
            catch (OperationCanceledException)
                when (cts.IsCancellationRequested)
            {
                // Expected cancellation.
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }
            finally
            {
                if (ReferenceEquals(_previewCts, cts))
                {
                    _previewCts = null;
                }

                cts.Dispose();
            }
        }


        public void ClearPreview()
        {
            _previewCts?.Cancel();
            PreviewVideo = null;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            _previewCts?.Cancel();

            _vlcPlayerService.MediaPlayer.LengthChanged -= OnLengthChanged;
            _vlcPlayerService.MediaPlayer.TimeChanged -= OnTimeChanged;
            _vlcPlayerService.VideoNameChanged -= OnVideoNameChanged;
        }
    }
}