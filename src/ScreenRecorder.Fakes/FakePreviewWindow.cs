using ScreenRecorder.Video;

namespace ScreenRecorder.Fakes
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class FakePreviewWindow : IPreviewWindow
    {
        public void Dispose() { }

        public void Display(IBitmapFrame Frame)
        {
            Frame.Dispose();
        }

        public void Show() { }

        public bool IsVisible => false;
    }
}
