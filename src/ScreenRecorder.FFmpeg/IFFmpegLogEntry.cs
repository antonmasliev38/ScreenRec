using System;

namespace ScreenRecorder.FFmpeg
{
    public interface IFFmpegLogEntry
    {
        void Write(string Line);

        string GetCompleteLog();

        event Action<int> ProgressChanged;
    }
}
