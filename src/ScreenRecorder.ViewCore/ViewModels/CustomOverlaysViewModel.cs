using ScreenRecorder.Video;

namespace ScreenRecorder.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class CustomOverlaysViewModel : OverlayListViewModel<CustomOverlaySettings>
    {
        public CustomOverlaysViewModel(Settings Settings) : base(Settings.TextOverlays)
        {
        }
    }
}
