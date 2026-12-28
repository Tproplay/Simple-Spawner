using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

#if MELONLOADER
using MelonLoader;
using Il2Cpp;
using PuPlantType = Il2CppNewPVZ.PlantType;
using PuZombieType = Il2CppNewPVZ.ZombieType;
#elif BEPINEX
using PuPlantType = NewPVZ.PlantType;
using PuZombieType = NewPVZ.ZombieType;
#endif

namespace SimpleSpawner;

public static class MagnetarIntegration
{
    private static bool? _isMagnetarLoaded;
    public static bool IsMagnetarLoaded
    {
        get
        {
            if (!_isMagnetarLoaded.HasValue)
            {
                try
                {
                    _isMagnetarLoaded = AppDomain.CurrentDomain.GetAssemblies()
                        .Any(a => string.Equals(a.GetName().Name, "Magnetar Client", StringComparison.OrdinalIgnoreCase) ||
                                  string.Equals(a.GetName().Name, "Magnetar_Client", StringComparison.OrdinalIgnoreCase));
                }
                catch
                {
                    _isMagnetarLoaded = false;
                }
            }
            return _isMagnetarLoaded.Value;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void Init()
    {
        if (!IsMagnetarLoaded) return;

        try
        {
            MagnetarRunner.Init();
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[SimpleSpawner] Magnetar integration failed to initialize: {ex.Message}");
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void SyncPlantSelection(PlantType plantType)
    {
        if (!IsMagnetarLoaded) return;
        MagnetarRunner.SyncPlantSelection(plantType);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void SyncZombieSelection(ZombieType zombieType)
    {
        if (!IsMagnetarLoaded) return;
        MagnetarRunner.SyncZombieSelection(zombieType);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void SyncPuPlantSelection(PuPlantType plantType)
    {
        if (!IsMagnetarLoaded) return;
        MagnetarRunner.SyncPuPlantSelection(plantType);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void SyncPuZombieSelection(PuZombieType zombieType)
    {
        if (!IsMagnetarLoaded) return;
        MagnetarRunner.SyncPuZombieSelection(zombieType);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void LogWarning(string v)
    {
        if (IsMagnetarLoaded)
        {
            MagnetarRunner.LogWarning(v);
        }
        else
        {
#if MELONLOADER
            MelonLogger.Warning($"[SimpleSpawner] {v}");
#endif
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static bool GetKeyDown(string bindId, bool trueIfNone)
    {
        if (!IsMagnetarLoaded) return false;
        return MagnetarRunner.GetKeyDown(bindId, trueIfNone);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static bool GetKey(string bindId, bool trueIfNone)
    {
        if (!IsMagnetarLoaded) return false;
        return MagnetarRunner.GetKey(bindId, trueIfNone);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static bool Active()
    {
        if (!IsMagnetarLoaded) return true;
        return MagnetarRunner.Active();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static bool IsPlantAnywhereActive()
    {
        if (!IsMagnetarLoaded) return false;
        return MagnetarRunner.IsPlantAnywhereActive();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void SyncIfDirty()
    {
        if (!IsMagnetarLoaded) return;
        MagnetarRunner.SyncIfDirty();
    }

    private static class MagnetarRunner
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void Init()
        {
            Magnetar_Client.Api.MagnetarApi.RegisterModule<SimpleSpawner>();
            Magnetar_Client.Api.MagnetarApi.LogMsg("Simple Spawner loaded");

            TryRestoreActiveFromProfile();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void TryRestoreActiveFromProfile()
        {
            if (SimpleSpawner.instance == null || !SimpleSpawner.instance.Active) return;

            try
            {
                string profilePath = Magnetar_Client.Api.PathsManager.GetProfilePath(Magnetar_Client.Utils.ProfileManager.CurrentProfile);
                if (File.Exists(profilePath))
                {
                    string text = File.ReadAllText(profilePath);
                    int modIdx = text.IndexOf("\"Simple Spawner\"", StringComparison.OrdinalIgnoreCase);
                    if (modIdx >= 0)
                    {
                        int activeIdx = text.IndexOf("\"Active\"", modIdx, StringComparison.OrdinalIgnoreCase);
                        if (activeIdx >= 0 && activeIdx - modIdx < 200)
                        {
                            int colonIdx = text.IndexOf(':', activeIdx);
                            if (colonIdx >= 0)
                            {
                                string sub = text.Substring(colonIdx + 1, Math.Min(20, text.Length - colonIdx - 1)).TrimStart();
                                if (sub.StartsWith("false", StringComparison.OrdinalIgnoreCase) && SimpleSpawner.instance.Active)
                                {
                                    SimpleSpawner.instance.Toggle();
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Silently ignore if profile is missing or unreadable
            }
        }

        private static void SyncSingleSelect(Magnetar_Client.UI.Setting.MultiSelectSetting setting, int selectedId, bool shouldSelect)
        {
            if (setting == null) return;

            foreach (int val in setting.SelectedValues.ToList())
            {
                if (!shouldSelect || val != selectedId) setting.Deselect(val);
            }

            if (shouldSelect)
            {
                setting.Select(selectedId);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void SyncPlantSelection(PlantType plantType)
        {
            SyncSingleSelect(SimpleSpawner.instance?.PlantSelectedSetting, (int)plantType, plantType != PlantType.Nothing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void SyncZombieSelection(ZombieType zombieType)
        {
            SyncSingleSelect(SimpleSpawner.instance?.ZombieSelectedSetting, (int)zombieType, zombieType != ZombieType.Nothing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void SyncPuPlantSelection(PuPlantType plantType)
        {
            SyncSingleSelect(SimpleSpawner.instance?.PuPlantSelectedSetting, (int)plantType, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void SyncPuZombieSelection(PuZombieType zombieType)
        {
            SyncSingleSelect(SimpleSpawner.instance?.PuZombieSelectedSetting, (int)zombieType, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void LogWarning(string v)
        {
            Magnetar_Client.Api.MagnetarApi.LogWarning(v);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static bool GetKeyDown(string bindId, bool trueIfNone)
        {
            if (SimpleSpawner.instance != null && SimpleSpawner.instance.Binds.TryGetValue(bindId, out var bind))
            {
                if (Magnetar_Client.Modules.Module.GetKeyComboDown(bind.BindKeys)) return true;
                return Config.CheckChordDown(bind.BindKeys, trueIfNone);
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static bool GetKey(string bindId, bool trueIfNone)
        {
            if (SimpleSpawner.instance != null && SimpleSpawner.instance.Binds.TryGetValue(bindId, out var bind))
            {
                if (Magnetar_Client.Modules.Module.GetKeyCombo(bind.BindKeys)) return true;
                return Config.CheckChordHeld(bind.BindKeys, trueIfNone);
            }
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static bool Active()
        {
            return SimpleSpawner.instance == null || SimpleSpawner.instance.Active;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static bool IsPlantAnywhereActive()
        {
            return Magnetar_Client.Modules.PlantAnywhere.instance != null &&
                   Magnetar_Client.Modules.PlantAnywhere.instance.Active;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void SyncIfDirty()
        {
            if (SimpleSpawner.instance == null) return;
            bool dirty = false;

            if (SimpleSpawner.instance.CardMaxUsesSetting != null &&
                SimpleSpawner.instance.CardMaxUsesSetting.Value != Config.CardMaxUses)
            {
                Config.CardMaxUses = SimpleSpawner.instance.CardMaxUsesSetting.Value;
#if MELONLOADER
                if (Config.entryCardMaxUses != null) Config.entryCardMaxUses.Value = Config.CardMaxUses;
#elif BEPINEX
                if (Config.entryCardMaxUses != null) Config.entryCardMaxUses.Value = Config.CardMaxUses;
#endif
                dirty = true;
            }

            if (SimpleSpawner.instance.VaseTypeSetting != null &&
                SimpleSpawner.instance.VaseTypeSetting.Value != Config.SelectedVaseType)
            {
                Config.SelectedVaseType = SimpleSpawner.instance.VaseTypeSetting.Value;
#if MELONLOADER
                if (Config.entryVaseType != null) Config.entryVaseType.Value = (int)Config.SelectedVaseType;
#elif BEPINEX
                if (Config.entryVaseType != null) Config.entryVaseType.Value = (int)Config.SelectedVaseType;
#endif
                dirty = true;
            }

            foreach (var bind in Config.AllBinds)
            {
                if (SimpleSpawner.instance.Binds.TryGetValue(bind.Id, out var magnetarBind))
                {
                    var magnetarKeys = magnetarBind.BindKeys ?? new List<KeyCode>();
                    string magnetarSerialized = Config.SerializeKeys(magnetarKeys);
                    string currentSerialized = Config.SerializeKeys(bind.Keys);

                    if (magnetarSerialized != currentSerialized)
                    {
                        bind.SetKeys(magnetarKeys);
                        dirty = true;
                    }
                }
            }

            if (dirty)
            {
#if MELONLOADER
                Config.spawnerCategory.SaveToFile(false);
#elif BEPINEX
                Core.Instance.Config.Save();
#endif
            }
        }
    }

    public class SimpleSpawner : Magnetar_Client.Modules.Module
    {
        public override string Name { get; set; } = "Simple Spawner";
        public override string Description { get; set; } = "A <color=red>Simple Spawner</color> mod for Pvz Fusion.";
        public override string SearchHints { get; set; } = "simplespawner spawnmod pvzfusion spawner unitspawner spawnzombies spawnplants";

        public override Magnetar_Client.Modules.ModuleCategory Category { get; set; } = Magnetar_Client.Modules.ModuleCategory.Addon;
        public override bool Active { get; set; } = true;
        public override bool DefaultActive { get; } = true;

        public static SimpleSpawner instance;

        public Magnetar_Client.UI.Setting.EntitySelectSetting PlantSelectedSetting;
        public Magnetar_Client.UI.Setting.EntitySelectSetting ZombieSelectedSetting;
        public Magnetar_Client.UI.Setting.EntitySelectSetting PuPlantSelectedSetting;
        public Magnetar_Client.UI.Setting.EntitySelectSetting PuZombieSelectedSetting;
        public Magnetar_Client.UI.Setting.IntSetting CardMaxUsesSetting;
        public Magnetar_Client.UI.Setting.SelectSetting<GridItemType> VaseTypeSetting;
        public Dictionary<string, Magnetar_Client.UI.Setting.BindSetting> Binds = new(StringComparer.OrdinalIgnoreCase);

        public SimpleSpawner()
        {
            instance = this;

            AllowInMode(Magnetar_Client.Api.ModuleFilterRegistry.ParallelUniverseRuleId);

            CreateCategory("Entities");

            PlantSelectedSetting = new Magnetar_Client.UI.Setting.EntitySelectSetting("Select Plant", Magnetar_Client.UI.Setting.EntitySelectSetting.Plant)
            {
                MaxSelection = 1,
                Width = 120,
                Tooltip = "Plant type to spawn for normal mode actions (plant, pot, card)",
                CustomNames = Magnetar_Client.Utils.Translator.TranslateEnum(typeof(PlantType)),
                Blacklist = Banned.PlantTypeBanned,
                OnSelectionChanged = (id, selected) =>
                {
                    if (selected)
                    {
                        UpdateHandler.plantTypeselected = (PlantType)id;
                    }
                    else if ((int)UpdateHandler.plantTypeselected == id)
                    {
                        UpdateHandler.plantTypeselected = PlantType.Nothing;
                    }
                },
            };
            AddSettings(PlantSelectedSetting);

            ZombieSelectedSetting = new Magnetar_Client.UI.Setting.EntitySelectSetting("Select Zombie", Magnetar_Client.UI.Setting.EntitySelectSetting.Zombie)
            {
                MaxSelection = 1,
                Width = 120,
                Tooltip = "Zombie type to spawn for normal mode actions (zombie, hypno, pot, card)",
                CustomNames = Magnetar_Client.Utils.Translator.TranslateEnum(typeof(ZombieType)),
                Blacklist = Banned.ZombieTypeBanned,
                OnSelectionChanged = (id, selected) =>
                {
                    if (selected)
                    {
                        UpdateHandler.zombieTypeselected = (ZombieType)id;
                    }
                    else if ((int)UpdateHandler.zombieTypeselected == id)
                    {
                        UpdateHandler.zombieTypeselected = ZombieType.Nothing;
                    }
                }
            };
            AddSettings(ZombieSelectedSetting);

            PuPlantSelectedSetting = new Magnetar_Client.UI.Setting.EntitySelectSetting("Select Plant (PU)", Magnetar_Client.UI.Setting.EntitySelectSetting.PuPlant)
            {
                MaxSelection = 1,
                Width = 120,
                Tooltip = "Plant type to spawn in Parallel Universe mode",
                CustomNames = Magnetar_Client.Utils.Translator.TranslateEnum(typeof(PuPlantType)),
                OnSelectionChanged = (id, selected) =>
                {
                    if (selected)
                    {
                        NewPvzHandler.plantTypeSelected = (PuPlantType)id;
                    }
                    else if (NewPvzHandler.plantTypeSelected.HasValue && (int)NewPvzHandler.plantTypeSelected.Value == id)
                    {
                        NewPvzHandler.plantTypeSelected = null;
                    }
                },
            };
            AddSettings(PuPlantSelectedSetting);

            PuZombieSelectedSetting = new Magnetar_Client.UI.Setting.EntitySelectSetting("Select Zombie (PU)", Magnetar_Client.UI.Setting.EntitySelectSetting.PuZombie)
            {
                MaxSelection = 1,
                Width = 120,
                Tooltip = "Zombie type to spawn in Parallel Universe mode",
                CustomNames = Magnetar_Client.Utils.Translator.TranslateEnum(typeof(PuZombieType)),
                OnSelectionChanged = (id, selected) =>
                {
                    if (selected)
                    {
                        NewPvzHandler.zombieTypeSelected = (PuZombieType)id;
                    }
                    else if (NewPvzHandler.zombieTypeSelected.HasValue && (int)NewPvzHandler.zombieTypeSelected.Value == id)
                    {
                        NewPvzHandler.zombieTypeSelected = null;
                    }
                },
            };
            AddSettings(PuZombieSelectedSetting);
            EndCategory();

            var categories = Config.AllBinds.GroupBy(b => b.Category);
            foreach (var group in categories)
            {
                CreateCategory(group.Key);
                if (string.Equals(group.Key, "Pots", StringComparison.OrdinalIgnoreCase))
                {
                    VaseTypeSetting = new Magnetar_Client.UI.Setting.SelectSetting<GridItemType>(
                        "Vase Type",
                        Config.VaseTypeOptions,
                        Config.SelectedVaseType
                    )
                    {
                        Tooltip = "Vase texture variant used when spawning pots (uses Plant Anywhere to bypass tile checks)",
                        OnSelectionChanged = (val) =>
                        {
                            Config.SelectedVaseType = val;
#if MELONLOADER
                            if (Config.entryVaseType != null) Config.entryVaseType.Value = (int)val;
#elif BEPINEX
                            if (Config.entryVaseType != null) Config.entryVaseType.Value = (int)val;
#endif
                        }
                    };
                    AddSettings(VaseTypeSetting);
                }

                if (string.Equals(group.Key, "Cards", StringComparison.OrdinalIgnoreCase))
                {
                    CardMaxUsesSetting = new Magnetar_Client.UI.Setting.IntSetting(
                        "Card Max Uses",
                        1,
                        5,
                        Config.CardMaxUses,
                        1,
                        int.MaxValue,
                        true,
                        false
                    )
                    {
                        Tooltip = "Maximum number of times a card spawned by Simple Spawner can be used",
                        OnValueChanged = (val) =>
                        {
                            Config.CardMaxUses = val;
#if MELONLOADER
                            if (Config.entryCardMaxUses != null) Config.entryCardMaxUses.Value = val;
#elif BEPINEX
                            if (Config.entryCardMaxUses != null) Config.entryCardMaxUses.Value = val;
#endif
                        }
                    };
                    AddSettings(CardMaxUsesSetting);
                }

                foreach (var bindDef in group)
                {
                    var keyList = new List<KeyCode>(bindDef.Keys);
                    var bind = new Magnetar_Client.UI.Setting.BindSetting(bindDef.DisplayName, keyList)
                    {
                        Tooltip = BindTooltips.TryGetValue(bindDef.Id, out var tip) ? tip : null
                    };
                    Binds[bindDef.Id] = bind;
                    AddSettings(bind);
                }
                EndCategory();
            }
        }

        private static readonly Dictionary<string, string> BindTooltips = new(StringComparer.OrdinalIgnoreCase)
        {
            // General
            ["SpawnPlant"] = "Spawns the selected plant at the mouse cursor",
            ["SpawnZombie"] = "Spawns the selected zombie at the mouse cursor",
            ["ToggleTimeScale"] = "Freezes or unfreezes game time",
            ["DeleteAllPlants"] = "Deletes all plants currently on the board",
            ["DeleteAllZombies"] = "Deletes all zombies currently on the board",

            // Zombies
            ["SpawnHypnoZombie"] = "Spawns the selected zombie hypnotized at the mouse cursor",
            ["SpawnBoss1"] = "Spawns Zomboss 1 at the mouse cursor",
            ["SpawnBoss2"] = "Spawns Zomboss 2 at the mouse cursor",
            ["SpawnHypnoBoss1"] = "Spawns a hypnotized Zomboss 1 at the mouse cursor",
            ["SpawnHypnoBoss2"] = "Spawns a hypnotized Zomboss 2 at the mouse cursor",

            // Pots
            ["SpawnPlantPot"] = "Spawns a vase containing the selected plant at the mouse cursor",
            ["SpawnZombiePot"] = "Spawns a vase containing the selected zombie at the mouse cursor",
            ["SpawnHypnoZombiePot"] = "Spawns a vase containing a hypnotized version of the selected zombie",
            ["SpawnBoss1Pot"] = "Spawns a vase containing Zomboss 1 at the mouse cursor",
            ["SpawnBoss2Pot"] = "Spawns a vase containing Zomboss 2 at the mouse cursor",
            ["SpawnHypnoBoss1Pot"] = "Spawns a vase containing a hypnotized Zomboss 1",
            ["SpawnHypnoBoss2Pot"] = "Spawns a vase containing a hypnotized Zomboss 2",

            // Pets
            ["PetGargantuar"] = "Spawns a Pet Gargantuar at the mouse cursor",
            ["PetFootball"] = "Spawns a Pet Football zombie at the mouse cursor",
            ["PetDrown"] = "Spawns a Pet Drown zombie at the mouse cursor",
            ["PetJackbox"] = "Spawns a Pet Jackbox zombie at the mouse cursor",
            ["PetSnowBoss"] = "Spawns a Pet Snow Boss at the mouse cursor",
            ["PetHorse"] = "Spawns a Pet Horse zombie at the mouse cursor",
            ["PetImp"] = "Spawns a Pet Imp at the mouse cursor",
            ["PetKirov"] = "Spawns a Pet Kirov at the mouse cursor",
            ["PetPaper"] = "Spawns a Pet Paper zombie at the mouse cursor",

            // Cards
            ["SpawnPlantCard"] = "Creates a usable card for the selected plant at the mouse cursor",
            ["SpawnZombieCard"] = "Creates a usable card for the selected zombie at the mouse cursor",
            ["SpawnBoss1Card"] = "Creates a usable card for Zomboss 1 at the mouse cursor",
            ["SpawnBoss2Card"] = "Creates a usable card for Zomboss 2 at the mouse cursor",

            // Items
            ["SpawnFertilizer"] = "Spawns a Fertilizer item at the mouse cursor",
            ["SpawnBucket"] = "Spawns a Bucket item at the mouse cursor",
            ["SpawnHelmet"] = "Spawns a Helmet item at the mouse cursor",
            ["SpawnJackbox"] = "Spawns a Jackbox item at the mouse cursor",
            ["SpawnPickaxe"] = "Spawns a Pickaxe item at the mouse cursor",
            ["SpawnMachine"] = "Spawns a Machine item at the mouse cursor",
            ["SpawnSuperMachine"] = "Spawns a Super Machine item at the mouse cursor",
            ["SpawnPortalHeart"] = "Spawns a Portal Heart item at the mouse cursor",
            ["SpawnSproutPotPrize"] = "Spawns a Sprout Pot Prize item at the mouse cursor",
        };

        public override void UpdateSettingVisibility()
        {
            bool inPu = Magnetar_Client.Api.ModuleFilterRegistry.IsRuleActive(Magnetar_Client.Api.ModuleFilterRegistry.ParallelUniverseRuleId);
            if (PlantSelectedSetting != null) PlantSelectedSetting.IsVisible = !inPu;
            if (ZombieSelectedSetting != null) ZombieSelectedSetting.IsVisible = !inPu;
            if (PuPlantSelectedSetting != null) PuPlantSelectedSetting.IsVisible = inPu;
            if (PuZombieSelectedSetting != null) PuZombieSelectedSetting.IsVisible = inPu;
        }

        public override void OnLanguageChanged()
        {
            if (PlantSelectedSetting != null)
                PlantSelectedSetting.CustomNames = Magnetar_Client.Utils.Translator.TranslateEnum(typeof(PlantType));

            if (ZombieSelectedSetting != null)
                ZombieSelectedSetting.CustomNames = Magnetar_Client.Utils.Translator.TranslateEnum(typeof(ZombieType));

            if (PuPlantSelectedSetting != null)
                PuPlantSelectedSetting.CustomNames = Magnetar_Client.Utils.Translator.TranslateEnum(typeof(PuPlantType));

            if (PuZombieSelectedSetting != null)
                PuZombieSelectedSetting.CustomNames = Magnetar_Client.Utils.Translator.TranslateEnum(typeof(PuZombieType));
        }
    }
}
