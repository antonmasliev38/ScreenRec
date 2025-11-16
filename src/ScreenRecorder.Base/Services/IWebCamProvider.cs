using System.Collections.Generic;

namespace ScreenRecorder.Webcam
{
    public interface IWebCamProvider
    {
        IEnumerable<IWebcamItem> GetSources();
    }
}

