using System.Runtime.InteropServices;

namespace Aion2EspOverlay.Infrastructure.Memory;

public interface IGameMemoryReader
{
    T Read<T>(ulong address) where T : unmanaged;
    string ReadCString(ulong address, int maxLen);
}

public sealed unsafe class GameMemoryReader : IGameMemoryReader
{
    private readonly IntPtr _processHandle;

    public GameMemoryReader(IntPtr processHandle) => _processHandle = processHandle;

    public T Read<T>(ulong address) where T : unmanaged
    {
        var buffer = stackalloc byte[sizeof(T)];
        if (!NativeMethods.ReadProcessMemory(_processHandle, (IntPtr)address, buffer, sizeof(T), out _))
            return default;
        return *(T*)buffer;
    }

    public string ReadCString(ulong address, int maxLen)
    {
        var buffer = stackalloc byte[maxLen];
        if (!NativeMethods.ReadProcessMemory(_processHandle, (IntPtr)address, buffer, maxLen, out var read))
            return string.Empty;
        int len = 0;
        while (len < (int)read && buffer[len] != 0) len++;
        return Marshal.PtrToStringAnsi((IntPtr)buffer, len) ?? string.Empty;
    }
}

internal static class NativeMethods
{
    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern unsafe bool ReadProcessMemory(
        IntPtr process, IntPtr baseAddress, byte* buffer, int size, out IntPtr bytesRead);
}