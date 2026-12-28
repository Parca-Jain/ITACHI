namespace Itachi.Voice;

/// <summary>
/// Suppress speaker leakage at capture time, before either recognizer sees it.
/// Keep the stream clock running with silence, including the short room echo
/// after playback drains. Only the microphone thread updates this state.
/// </summary>
internal sealed class PlaybackGuard
{
    const int TailMs = 240;
    long _until = long.MinValue;

    public float[] Filter(float[] frame, long now, bool playing, bool headphones, bool echoCancelled, bool force)
    {
        if (headphones || (echoCancelled && !force))
        {
            _until = long.MinValue;
            return frame;
        }
        if (playing) _until = now + TailMs;
        return now < _until ? new float[frame.Length] : frame;
    }
}
