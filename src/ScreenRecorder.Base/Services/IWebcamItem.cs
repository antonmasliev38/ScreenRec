using System;

namespace ScreenRecorder.Webcam
{
    public interface IWebcamItem
    {
        string Name { get; }

        IWebcamCapture BeginCapture(Action OnClick);
    }
}
