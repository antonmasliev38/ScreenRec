using System;

namespace ScreenRecorder.Hotkeys
{
    public interface IHotkeyListener
    {
        event Action<int> HotkeyReceived;
    }
}
