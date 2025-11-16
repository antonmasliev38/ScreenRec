using System;

namespace ScreenRecorder
{
    public interface IRemoveRequester
    {
        event Action RemoveRequested;
    }
}
