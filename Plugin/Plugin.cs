using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.NET.Common;
using BepInExResoniteShim;
using FrooxEngine;

namespace KeyRepeatAdjust;

[ResonitePlugin(PluginMetadata.GUID, PluginMetadata.NAME, PluginMetadata.VERSION, PluginMetadata.AUTHORS, PluginMetadata.REPOSITORY_URL)]
[BepInDependency(BepInExResoniteShim.PluginMetadata.GUID, BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency(BepisResoniteWrapper.PluginMetadata.GUID, BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BasePlugin
{
#nullable disable
    internal static new ManualLogSource Log;
    internal static ConfigEntry<float> RepeatDelay;
    internal static ConfigEntry<float> RepeatInterval;
#nullable enable

    public override void Load()
    {
        Log = base.Log;

        RepeatDelay = Config.Bind("General", "RepeatDelay", 0.25f,
            "Amount of time in seconds before a key will be automatically pressed while holding it.");
        RepeatInterval = Config.Bind("General", "RepeatInterval", 30f,
            "Amount of presses per second that will be performed while holding a key.");
        
        BepisResoniteWrapper.ResoniteHooks.OnEngineReady += () =>
        {
            Engine.Current.InputInterface.KeyRepeatWait = RepeatDelay.Value;
            Engine.Current.InputInterface.KeyRepeatInterval = 1f/RepeatInterval.Value;
        };
        
        RepeatDelay.SettingChanged += (_, _) => 
            Engine.Current.InputInterface.KeyRepeatWait = RepeatDelay.Value;
        RepeatDelay.SettingChanged += (_, _) => 
            Engine.Current.InputInterface.KeyRepeatInterval = 1f/RepeatInterval.Value;
    }
}
