using System;
using System.Numerics;
using System.Runtime.InteropServices;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Object;

namespace AnoMech.Core.Native.Implementations.Packets;

[StructLayout(LayoutKind.Explicit, Size = 0x278)]
internal unsafe struct CommonSpawnData
{
    [FieldOffset(0x00)] public ulong TargetId;
    [FieldOffset(0x10)] public WeaponModelId MainhandWeaponModel;
    [FieldOffset(0x18)] public WeaponModelId OffhandWeaponModel;
    [FieldOffset(0x30)] public uint BaseId;
    [FieldOffset(0x34)] public uint NameId;
    [FieldOffset(0x38)] public uint LayoutId;
    [FieldOffset(0x3C)] public uint ObjectType;
    [FieldOffset(0x40)] public uint EventId;
    [FieldOffset(0x44)] public uint OwnerId;
    [FieldOffset(0x48)] public uint TetherTargetId;
    [FieldOffset(0x4C)] public uint MaxHealthPoints;
    [FieldOffset(0x50)] public uint HealthPoints;
    [FieldOffset(0x54)] public uint DisplayFlags;
    [FieldOffset(0x5A)] public ushort MaxResourcePoints;
    [FieldOffset(0x5C)] public ushort ResourcePoints;
    [FieldOffset(0x60)] public ushort ModelChara;
    [FieldOffset(0x62)] public ushort Rotation;
    [FieldOffset(0x6E)] public byte SpawnIndex;
    [FieldOffset(0x6F)] public CharacterModes CharacterMode;
    [FieldOffset(0x71)] public ObjectKind ObjectKind;
    [FieldOffset(0x72)] public byte SubKind;
    [FieldOffset(0x75)] public byte Battalion;
    [FieldOffset(0x76)] public byte Level;
    [FieldOffset(0x77)] public byte ClassJobId;
    [FieldOffset(0x82)] public byte ModelScaleId;
    [FieldOffset(0x83)] public byte ModelState;
    [FieldOffset(0x84)] public byte ModelAttributeFlags;
    [FieldOffset(0x85)] public byte AnimationState;
    [FieldOffset(0x88)] private fixed byte statusEffects[30 * 12];
    [FieldOffset(0x1F0)] public Vector3 Position;
    [FieldOffset(0x1FC)] private fixed uint equipmentModels[10];
    [FieldOffset(0x232)] private fixed byte name[32];
    [FieldOffset(0x252)] public CustomizeData CustomizeData;

    [StructLayout(LayoutKind.Explicit, Size = 12)]
    public struct StatusEffect
    {
        [FieldOffset(0)] public ushort StatusId;
        [FieldOffset(2)] public ushort Param;
        [FieldOffset(4)] public float RemainingTime;
        [FieldOffset(8)] public uint SourceObjectId;
    }
}

[StructLayout(LayoutKind.Explicit, Size = 0x290)]
internal struct SpawnNpcPacket
{
    [FieldOffset(0x08)] public byte CharacterDataFlags;
    [FieldOffset(0x0D)] public byte LinkRange;
    [FieldOffset(0x10)] public CommonSpawnData Common;
}

[StructLayout(LayoutKind.Explicit, Size = 0x298)]
internal struct SpawnPlayerPacket
{
    [FieldOffset(0x14)] public ushort CurrentWorldId;
    [FieldOffset(0x16)] public ushort HomeWorldId;
    [FieldOffset(0x20)] public CommonSpawnData Common;
}

[StructLayout(LayoutKind.Explicit, Size = 0x40)]
internal struct SpawnObjectPacket
{
    [FieldOffset(0x00)] public byte ObjectIndex;
    [FieldOffset(0x01)] public byte ObjectKind;
    [FieldOffset(0x02)] public byte TargetableStatus;
    [FieldOffset(0x03)] public bool IsHidden;
    [FieldOffset(0x04)] public uint BaseId;
    [FieldOffset(0x08)] public uint EntityId;
    [FieldOffset(0x0C)] public uint LayoutId;
    [FieldOffset(0x10)] public uint EventId;
    [FieldOffset(0x14)] public uint OwnerId;
    [FieldOffset(0x18)] public uint GimmickId;
    [FieldOffset(0x1C)] public float Radius;
    [FieldOffset(0x22)] public ushort Rotation;
    [FieldOffset(0x24)] public ushort FateId;
    [FieldOffset(0x26)] public byte EventState;
    [FieldOffset(0x30)] public uint Arg2;
    [FieldOffset(0x34)] public float PositionX;
    [FieldOffset(0x38)] public float PositionY;
    [FieldOffset(0x3C)] public float PositionZ;
}

internal static unsafe class SpawnPacketHandlers
{
    private static readonly delegate* unmanaged<uint, SpawnNpcPacket*, void> spawnNpc =
        (delegate* unmanaged<uint, SpawnNpcPacket*, void>)Plugin.SigScanner.ScanText("48 89 5C 24 ?? 57 48 81 EC ?? ?? ?? ?? 48 8B DA 8B F9 E8 ?? ?? ?? ?? 3C ?? 75 ?? E8 ?? ?? ?? ?? 3C ?? 75 ?? 80 BB ?? ?? ?? ?? ?? 75 ?? 8B 05 ?? ?? ?? ?? 39 43 ?? 0F 85 ?? ?? ?? ?? 0F B6 53 ?? 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 0F B6 53 ?? 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8D 44 24 ?? C7 44 24 ?? ?? ?? ?? ?? BA ?? ?? ?? ?? 66 90 48 8D 80 ?? ?? ?? ?? ?? ?? ?? 0F 10 4B ?? 48 8D 9B ?? ?? ?? ?? 0F 11 40 ?? 0F 10 43 ?? 0F 11 48 ?? 0F 10 4B ?? 0F 11 40 ?? 0F 10 43 ?? 0F 11 48 ?? 0F 10 4B ?? 0F 11 40 ?? 0F 10 43 ?? 0F 11 48 ?? 0F 10 4B ?? 0F 11 40 ?? 0F 11 48 ?? 48 83 EA ?? 75 ?? ?? ?? ?? 4C 8D 44 24");
    private static readonly delegate* unmanaged<uint, SpawnPlayerPacket*, void> spawnPlayer =
        (delegate* unmanaged<uint, SpawnPlayerPacket*, void>)Plugin.SigScanner.ScanText("48 89 5C 24 ?? 57 48 81 EC ?? ?? ?? ?? 48 8B DA 8B F9 0F B6 92");
    private static readonly delegate* unmanaged<uint, SpawnObjectPacket*, void> spawnObject =
        (delegate* unmanaged<uint, SpawnObjectPacket*, void>)Plugin.SigScanner.ScanText("40 53 57 48 83 EC ?? F6 42");

    public static void Initialize()
    {
        if (spawnNpc == null || spawnPlayer == null || spawnObject == null)
            throw new InvalidOperationException("A TC spawn packet handler could not be resolved.");
    }

    public static void SpawnNpc(uint entityId, SpawnNpcPacket* packet) => spawnNpc(entityId, packet);
    public static void SpawnPlayer(uint entityId, SpawnPlayerPacket* packet) => spawnPlayer(entityId, packet);
    public static void SpawnObject(uint entityId, SpawnObjectPacket* packet) => spawnObject(entityId, packet);
}
