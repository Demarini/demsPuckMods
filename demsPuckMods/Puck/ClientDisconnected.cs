using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public readonly struct ClientDisconnected : IClientEvent
{
}
