using NAudio.CoreAudioApi;

namespace ScreenRecorder.Audio
{
    class WasapiCaptureProvider : NAudioProvider
    {
        public WasapiCaptureProvider(MMDevice Device)
            : base(new WasapiCapture(Device)) { }
    }
}
