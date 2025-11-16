using System.Collections.Generic;

namespace ScreenRecorder.FFmpeg
{
    public interface IFFmpegLogRepository : IEnumerable<IFFmpegLogEntry>
    {
        IFFmpegLogEntry CreateNew(string Name, string Args);

        void Remove(IFFmpegLogEntry Entry);
    }
}
