using System.Linq;

namespace AnoMech.Core.Native.Implementations.Interop;

// Downloads per-version ZoneDown opcode allowlist from Hyperborea's GitHub so the
// packet firewall stays current after game patches. Runs asynchronously on first
// plugin load when the stored game version doesn't match the running binary.
// The TC port uses its exact-client profile instead of the global download described above.
internal static class OpcodeUpdater
{
    private static string CurrentVersion =>
        $"{TcClientProfile.SupportedVersion}_{typeof(OpcodeUpdater).Assembly.GetName().Version}";

    internal static void Apply()
    {
        TcClientProfile.Validate();
        uint[] opcodes = [TcClientProfile.KeyRefreshOpcode];
        if (CurrentVersion == Plugin.Config.ZoneFirewallGameVersion
            && Plugin.Config.ZoneDownOpcodes.SequenceEqual(opcodes))
        {
            Plugin.Log.Information("[OpcodeUpdater] Opcodes are current.");
            return;
        }
        Plugin.Config.ZoneDownOpcodes = opcodes;
        Plugin.Config.ZoneFirewallGameVersion = CurrentVersion;
        Plugin.Config.Save();
        Plugin.Log.Information($"[OpcodeUpdater] Using TC {TcClientProfile.SupportedVersion} firewall profile.");
    }
}
