using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Aion2EspOverlay.Infrastructure.Process;

public interface IProcessAttacher
{
    bool TryAttach(out int pid);
    void Detach();
}

public sealed class Aion2ProcessAttacher : IProcessAttacher
{
    private static readonly string[] KnownNames =
    {
        "Aion2", "Aion2Client", "Aion2_x64", "Aion2KR"
    };

    private IntPtr _handle = IntPtr.Zero;

    public bool TryAttach(out int pid)
    {
        pid = 0;
        foreach (var name in KnownNames)
        {
            var procs = System.Diagnostics.Process.GetProcessesByName(name);
            if (procs.Length == 0) continue;

            var p = procs[0];
            _handle = NativeMethods.OpenProcess(
                NativeMethods.PROCESS_VM_READ | NativeMethods.PROCESS_VM_WRITE | NativeMethods.PROCESS_QUERY_INFORMATION,
                false, p.Id);

            if (_handle == IntPtr.Zero) continue;
            pid = p.Id;
            return true;
        }
        return false;
    }

    public void Detach()
    {
        if (_handle != IntPtr.Zero)
        {
            NativeMethods.CloseHandle(_handle);
            _handle = IntPtr.Zero;
        }
    }
}

internal static class NativeMethods
{
    public const int PROCESS_VM_READ = 0x0010;
    public const int PROCESS_VM_WRITE = 0x0020;
    public const int PROCESS_QUERY_INFORMATION = 0x0400;

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr OpenProcess(int access, bool inherit, int pid);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool CloseHandle(IntPtr handle);
}