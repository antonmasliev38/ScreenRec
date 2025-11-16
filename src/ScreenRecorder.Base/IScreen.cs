using System.Drawing;

namespace ScreenRecorder.Video
{
    public interface IScreen
    {
        Rectangle Rectangle { get; }

        string DeviceName { get; }
    }
}
