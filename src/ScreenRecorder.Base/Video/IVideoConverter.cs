using System;
using System.Threading.Tasks;

namespace ScreenRecorder.Video
{
    public interface IVideoConverter
    {
        string Name { get; }

        string Extension { get; }

        Task StartAsync(VideoConverterArgs Args, IProgress<int> Progress);
    }
}

