using System;
using System.Numerics;
using System.Runtime.InteropServices;
using FFXIVClientStructs.FFXIV.Client.System.Framework;

namespace AnoMech.Core.Native.Implementations.Interop;

internal static unsafe class TcClientProfile
{
    public const string SupportedVersion = "2026.11.05.0000.0000";
    public const ushort HeartbeatOpcode = 0x13C;
    public const ushort ActionEffect1Opcode = 0x368;
    public const ushort ActionEffect8Opcode = 0x14F;
    public const ushort KeyRefreshOpcode = 0x3B0;

    public static bool AllowsIncoming(ushort opcode) => opcode == KeyRefreshOpcode;

    public static bool AnchorHeartbeat(nint packetAddress, Vector3 position, float rotation)
    {
        var packet = (HeartbeatPacket*)packetAddress;
        if (packet->PayloadSize != 0x30) return false;
        packet->Position = position;
        packet->Rotation = rotation;
        return true;
    }

    public static void Validate()
    {
        var version = new string(Framework.Instance()->GameVersionString);
        if (version != SupportedVersion)
            throw new NotSupportedException($"AnoMech TC supports client {SupportedVersion}; installed client is {version}.");
    }

    [StructLayout(LayoutKind.Explicit, Size = 0x40)]
    private struct HeartbeatPacket
    {
        [FieldOffset(0x08)] public ulong PayloadSize;
        [FieldOffset(0x2C)] public Vector3 Position;
        [FieldOffset(0x38)] public float Rotation;
    }
}
