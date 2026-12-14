namespace VideoPlayerPro.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly VlcPlayerService _vlcPlayerService;
    private PreviewGeneratorService _previewGeneratorService;

    public MainViewModel()
    {
        _vlcPlayerService = new VlcPlayerService();
        _previewGeneratorService = new PreviewGeneratorService();

        Audio = new AudioViewModel(_vlcPlayerService);
        Media = new MediaViewModel(_vlcPlayerService, _previewGeneratorService);
        FileCommands = new FileCommands(_vlcPlayerService);
    }

    public AudioViewModel Audio { get; }
    public MediaViewModel Media { get; }
    public IconsProviderService IconsProviderService { get; } = new IconsProviderService();
    public MediaPlayer MediaPlayer => _vlcPlayerService.MediaPlayer;
    public FileCommands FileCommands { get; }
}