using System;

namespace ScreenRecorder.MouseKeyHook
{
    interface IKeyRecord
    {
        DateTime TimeStamp { get; }

        string Display { get; }

        bool Control { get; }
        bool Shift { get; }
        bool Alt { get; }
    }
}
