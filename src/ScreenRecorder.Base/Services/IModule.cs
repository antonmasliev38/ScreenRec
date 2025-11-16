using System;

namespace ScreenRecorder
{
    public interface IModule : IDisposable
    {
        void OnLoad(IBinder Binder);
    }
}
