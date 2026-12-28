using Itachi.Voice;

namespace Itachi.Tests;

public class PlaybackGuardTests
{
    [Fact]
    public void Speakers_suppress_leakage_and_room_echo_then_resume_without_mutating_input()
    {
        var guard = new PlaybackGuard();
        float[] frame = [.4f, -.2f];
        float[] Capture(long ms, bool playing) => guard.Filter(frame, ms, playing, false, false, false);
        Assert.Same(frame, Capture(0, false));
        Assert.Equal(new float[2], Capture(32, true));
        Assert.Equal(new float[2], Capture(4000, true));
        Assert.Equal(new float[2], Capture(4239, false));
        Assert.Same(frame, Capture(4240, false));
        Assert.Equal(.4f, frame[0]);
    }

    [Theory]
    [InlineData(true, false, true, false)]
    [InlineData(true, true, false, false)]
    [InlineData(false, true, false, false)]
    [InlineData(false, true, true, true)]
    [InlineData(false, false, false, true)]
    public void Headphones_and_effective_echo_cancellation_allow_interruptions(bool phones, bool aec, bool force, bool suppressed)
    {
        var guard = new PlaybackGuard();
        float[] frame = [.6f];
        var result = guard.Filter(frame, 100, true, phones, aec, force);
        Assert.Equal(suppressed ? 0f : .6f, result[0]);
        Assert.Same(frame, guard.Filter(frame, 101, true, true, aec, force));
        Assert.Same(frame, guard.Filter(frame, 102, false, false, false, false));
    }
}
