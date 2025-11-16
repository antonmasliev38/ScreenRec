using System;

namespace ScreenRecorder.Video
{
    interface ITargetDeviceContext : IDisposable
    {
        IntPtr GetDC();

        IBitmapFrame DummyFrame { get; }

        IEditableFrame GetEditableFrame();
    }
}

