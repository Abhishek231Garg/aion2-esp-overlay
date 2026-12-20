using Aion2EspOverlay.Core.Models;

namespace Aion2EspOverlay.Core.State;

public sealed class OverlayState
{
    private int _attachedPid;
    private long _frameSeq;

    public event EventHandler<EspFrame>? EspFrameUpdated;

    public int AttachedPid => Volatile.Read(ref _attachedPid);
    public bool IsAttached => AttachedPid != 0;
    public long FrameSequence => Interlocked.Read(ref _frameSeq);

    public void SetAttachedPid(int pid) => Volatile.Write(ref _attachedPid, pid);
    public void ClearAttachment() => Volatile.Write(ref _attachedPid, 0);

    public void PublishFrame(EspFrame frame)
    {
        Interlocked.Increment(ref _frameSeq);
        EspFrameUpdated?.Invoke(this, frame);
    }
}