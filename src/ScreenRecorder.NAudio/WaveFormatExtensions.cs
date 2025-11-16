using Wf = NAudio.Wave.WaveFormat;
using WfEnc = NAudio.Wave.WaveFormatEncoding;

namespace ScreenRecorder.Audio
{
    static class WaveFormatExtensions
    {
        public static WaveFormat ToScreenRecorder(this Wf Wf)
        {
            return Wf.Encoding == WfEnc.IeeeFloat
                ? WaveFormat.CreateIeeeFloatWaveFormat(Wf.SampleRate, Wf.Channels)
                : new WaveFormat(Wf.SampleRate, Wf.BitsPerSample, Wf.Channels);
        }
    }
}

