using ScreenRecorder.Audio;
using ScreenRecorder.Video;

namespace ScreenRecorder.ViewModels
{
    public class RecordingModelParams
    {
        public IVideoSourceProvider VideoSourceKind { get; set; }

        public IVideoWriterItem VideoWriter { get; set; }

        public IAudioItem Speaker { get; set; }

        public IAudioItem Microphone { get; set; }
    }
}
