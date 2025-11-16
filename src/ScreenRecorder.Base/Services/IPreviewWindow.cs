using System;

namespace ScreenRecorder.Video
{
    public interface IPreviewWindow : IDisposable
    {
        void Display(IBitmapFrame Frame);

        void Show();

        bool IsVisible { get; }
    }
}
