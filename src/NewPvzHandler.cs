using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

#if MELONLOADER
using PuBoard = Il2CppNewPVZ.Board;
using PuEntityManager = Il2CppNewPVZ.EntityManager;
using PuPlantType = Il2CppNewPVZ.PlantType;
using PuZombieType = Il2CppNewPVZ.ZombieType;
using PuAlmanacMenu = Il2CppNewPVZ.AlmanacMenu;
using PuPlantDataAsset = Il2CppNewPVZ.PlantDataAsset;
using PuZombieDataAsset = Il2CppNewPVZ.ZombieDataAsset;
#elif BEPINEX
using PuBoard = NewPVZ.Board;
using PuEntityManager = NewPVZ.EntityManager;
using PuPlantType = NewPVZ.PlantType;
using PuZombieType = NewPVZ.ZombieType;
using PuAlmanacMenu = NewPVZ.AlmanacMenu;
using PuPlantDataAsset = NewPVZ.PlantDataAsset;
using PuZombieDataAsset = NewPVZ.ZombieDataAsset;
#endif

namespace SimpleSpawner
{
    public static class NewPvzHandler
    {
        public static PuPlantType? plantTypeSelected = null;
        public static PuZombieType? zombieTypeSelected = null;

        public static bool IsActive => PuBoard.Instance != null;

        public static void Update()
        {
            var board = PuBoard.Instance;
            if (board == null) return;

            // ========================================================
            // 1. 3-KEY DELETION COMBINATIONS
            // ========================================================
            if (Config.KeyDeleteAllPlants.IsDown())
            {
                if (board.plants != null)
                {
                    for (int i = board.plants.Count - 1; i >= 0; i--)
                    {
                        var plant = board.plants[i];
                        if (plant != null) plant.Die();
                    }
                }
                return;
            }

            if (Config.KeyDeleteAllZombies.IsDown())
            {
                if (board.zombies != null)
                {
                    for (int i = board.zombies.Count - 1; i >= 0; i--)
                    {
                        var zombie = board.zombies[i];
                        if (zombie != null) zombie.Die();
                    }
                }
                return;
            }

            // ========================================================
            // 2. 1-KEY BASE SPAWNS & CONTROLS
            // ========================================================
            if (Config.KeySpawnPlant.IsDown())
            {
                if (plantTypeSelected.HasValue && PuEntityManager.Instance != null)
                {
                    var grid = board.MouseGrid;
                    if (grid != null)
                    {
                        PuEntityManager.Instance.CreatePlant(board, plantTypeSelected.Value, grid.column, grid.row);
                    }
                }
                return;
            }

            if (Config.KeySpawnZombie.IsDown())
            {
                if (zombieTypeSelected.HasValue && PuEntityManager.Instance != null)
                {
                    var grid = board.MouseGrid;
                    if (grid != null)
                    {
                        Camera cam = board.SceneCamera != null ? board.SceneCamera : Camera.main;
                        float x = cam != null ? cam.ScreenToWorldPoint(Input.mousePosition).x : 0f;
                        PuEntityManager.Instance.CreateZombie(board, zombieTypeSelected.Value, x, grid.row);
                    }
                }
                return;
            }

            if (Config.KeyToggleTimeScale.IsDown())
            {
                Time.timeScale = Time.timeScale != 0 ? 0 : 1;
                return;
            }
        }

        // ==========================================
        // HARMONY PATCHES (NewPVZ / Parallel Universe)
        // ==========================================
        [HarmonyPatch(typeof(PuAlmanacMenu), "SelectEntry")]
        public static class PuAlmanacMenu_SelectEntry_Patch
        {
            private static PropertyInfo _plantProp;
            private static FieldInfo _plantField;
            private static PropertyInfo _zombieProp;
            private static FieldInfo _zombieField;
            private static bool _membersCached;

            private static void EnsureCached(Type entryType)
            {
                if (_membersCached) return;
                _membersCached = true;
                const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
                _plantProp = entryType.GetProperty("plant", flags);
                _plantField = entryType.GetField("plant", flags);
                _zombieProp = entryType.GetProperty("zombie", flags);
                _zombieField = entryType.GetField("zombie", flags);
            }

            [HarmonyPostfix]
            public static void Postfix(object __0)
            {
                if (__0 == null) return;

                EnsureCached(__0.GetType());

                var plantAsset = (_plantProp != null ? _plantProp.GetValue(__0) : _plantField?.GetValue(__0)) as PuPlantDataAsset;
                if (plantAsset != null)
                {
                    plantTypeSelected = plantAsset.thePlantType;
                    if (MagnetarIntegration.IsMagnetarLoaded)
                    {
                        MagnetarIntegration.SyncPuPlantSelection(plantAsset.thePlantType);
                    }
                }

                var zombieAsset = (_zombieProp != null ? _zombieProp.GetValue(__0) : _zombieField?.GetValue(__0)) as PuZombieDataAsset;
                if (zombieAsset != null)
                {
                    zombieTypeSelected = zombieAsset.theZombieType;
                    if (MagnetarIntegration.IsMagnetarLoaded)
                    {
                        MagnetarIntegration.SyncPuZombieSelection(zombieAsset.theZombieType);
                    }
                }
            }
        }
    }
}
