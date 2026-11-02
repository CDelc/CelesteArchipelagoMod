using Celeste.Mod.CelesteArchipelago.ArchipelagoData;
using System;
using System.Collections.Generic;
using static Celeste.Mod.CelesteArchipelago.ArchipelagoData.ArchipelagoMapper;

namespace Celeste.Mod.CelesteArchipelago;

public class CelesteArchipelagoModuleSettings : EverestModuleSettings
{

    [SettingIgnore]
    public string Address { get; set; } = "archipelago.gg";
    [SettingIgnore]
    [SettingMinLength(1)]
    [SettingMaxLength(16)]
    public string PlayerName { get; set; } = "Player";
    [SettingIgnore]
    public string Password { get; set; } = "";
    public bool ServerMessages { get; set; } = true;

    public bool DisplayRoomName { get; set; } = true;

    public bool ShowLevelWaypoints { get; set; } = true;

    public bool HideProgressionHighlighting { get; set; } = false;



    [SettingIgnore]
    public Dictionary<int, bool> DebugMechanicUnlocks { get; set; } = new();

#if DEBUG
    public bool Debug { get; set; } = false;
#endif

    public bool IsDebugOverrideEnabled(int value)
    {
#if DEBUG
        return DebugMechanicUnlocks.TryGetValue(value, out bool on) ? on : false;
#else
        return false;
#endif
    }

}