using System;
using System.Drawing;
using ScreenRecorder.Video;

namespace ScreenRecorder.Webcam
{
    public interface IWebcamCapture : IDisposable
    {
        IBitmapImage Capture(IBitmapLoader BitmapLoader);

        int Width { get; }

        int Height { get; }

        void UpdatePreview(IWindow Window, Rectangle Location);
    }
}
