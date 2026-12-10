using Celeste.Mod.CelesteArchipelago.ArchipelagoData;
using Celeste.Mod.CelesteArchipelago.Modifications;
using FMOD.Studio;
using Microsoft.Xna.Framework;
using Monocle;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Celeste.Mod.CelesteArchipelago;

public class CelesteArchipelagoModule : EverestModule {

    public static readonly string MOD_VERSION = "1.3.4";
    public static readonly string APWORLD_MINIMUM_VERSION = "1.3.2";

    private const string OpenWorldModID = "Archipelago Open World"; // This is here to prevent conflicts

    public static CelesteArchipelagoModule Instance { get; private set; }

    public override Type SettingsType => typeof(CelesteArchipelagoModuleSettings);
    public static CelesteArchipelagoModuleSettings Settings => (CelesteArchipelagoModuleSettings) Instance._Settings;

    public override Type SessionType => typeof(CelesteArchipelagoModuleSession);
    public static CelesteArchipelagoModuleSession Session => (CelesteArchipelagoModuleSession) Instance._Session;

    public override Type SaveDataType => typeof(CelesteArchipelagoModuleSaveData);
    public static CelesteArchipelagoModuleSaveData SaveData => (CelesteArchipelagoModuleSaveData) Instance._SaveData;

    public CelesteArchipelagoModule() {
        Instance = this;
#if DEBUG
        // debug builds use verbose logging
        Logger.SetLogLevel(nameof(CelesteArchipelagoModule), LogLevel.Verbose);
#else
        // release builds use info logging to reduce spam in log files
        Logger.SetLogLevel(nameof(CelesteArchipelagoModule), LogLevel.Info);
#endif
    }

    public static bool IsInArchipelagoSave => global::Celeste.SaveData.Instance != null && global::Celeste.SaveData.Instance.FileSlot == Constants.SAVE_ID;

#if DEBUG
    public static bool shouldModMechanics => IsInArchipelagoSave || Settings.Debug;
#else
    public static bool shouldModMechanics => IsInArchipelagoSave;
#endif

    public static HashSet<object> DeactivatedMechanics = new HashSet<object>();
    public static Dictionary<object, Color> SpriteColors = new Dictionary<object, Color>();

    public override void Load() {

        bool isOpenWorldPresent = Everest.Modules.Any(module =>
                module.Metadata != null &&
                module.Metadata.Name.Equals(OpenWorldModID, StringComparison.OrdinalIgnoreCase)
            );

        if (isOpenWorldPresent)
        {
            Logger.Log(LogLevel.Warn, "CelesteArchipelago", "Celeste Open World Archipelago Mod detected: The mod for the APWorld: celeste_modded can not be enabled.");
            return;
        }


        new ArchipelagoManager(Celeste.Instance);

        foreach (var item in Constants.modifications)
        {
            item.Load();
        }
        Log("CelesteArchipelago Mod Loaded");
    }


    public override void Unload() {
        foreach (var item in Constants.modifications)
        {
            item.Unload();
        }
    }

    public static void Log(string message)
    {
        Logger.Log(LogLevel.Info, "CelesteArchipelago", message);
    }

    public static void Error(string message)
    {
        Logger.Log(LogLevel.Error, "CelesteArchipelago", message);
    }

    public static Type FindType(string fullName)
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            var type = asm.GetType(fullName);
            if (type != null) return type;
        }
        return null;
    }

    public override void CreateModMenuSection(TextMenu menu, bool inGame, EventInstance snapshot)
    {
        base.CreateModMenuSection(menu, inGame, snapshot);

#if DEBUG
        List<ArchipelagoMapper.Mechanic> mechanics = Enum.GetValues(typeof(ArchipelagoMapper.Mechanic)).Cast<ArchipelagoMapper.Mechanic>()
            .Where(v => (int)v < 1000).ToList<ArchipelagoMapper.Mechanic>();

        menu.Add(new TextMenu.SubHeader("Debug Overrides [CELETE ARCHIPELAGO DEBUG MODE MUST BE ON]"));
        foreach (ArchipelagoMapper.Mechanic mech in mechanics)
        {
            int captured = (int)mech;
            menu.Add(new TextMenu.OnOff($"{captured}: {mech.ToString()}", Settings.IsDebugOverrideEnabled(captured))
                .Change(on => Settings.DebugMechanicUnlocks[captured] = on));
        }
#endif
    }
}
