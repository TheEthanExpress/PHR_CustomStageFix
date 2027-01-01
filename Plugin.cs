using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

namespace PhrCustomStageFix
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed class Plugin : BasePlugin
    {
        public const string PluginGuid = "com.phr.customstagefix";
        public const string PluginName = "PHR Custom Stage Fix";
        public const string PluginVersion = "0.3.1";

        internal static ManualLogSource LogSource { get; private set; }
        internal static bool DebugLogging { get; private set; }

        public override void Load()
        {
            LogSource = Log;
            ConfigEntry<bool> debug = Config.Bind("Diagnostics", "Debug Logging", false,
                "Writes periodic player/physics state to the log for troubleshooting.");
            DebugLogging = debug.Value;
            AddComponent<StageFixManager>();
            Log.LogInfo($"{PluginName} v{PluginVersion} loaded. DebugLogging={DebugLogging}");
        }
    }
}
