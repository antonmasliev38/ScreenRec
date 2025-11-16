using System;
using System.Drawing;

namespace ScreenRecorder.Video
{
    public interface IVideoSourcePicker
    {
        IWindow PickWindow(Predicate<IWindow> Filter = null);

        IScreen PickScreen();

        Rectangle? PickRegion();
    }
}
