using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace Cjayride.MLZTrailScrolls
{
    internal static class TrailRecipeCosts
    {
        private static readonly (string RecipeSuffix, string DefaultReqs)[] Offerings =
        {
            ("Frigga", "TrophyEikthyr:1,TrophyTheElder:1,Ooze:20,Thistle:250,AncientBark:100,Coins:1000"),
            ("Balder", "TrophyWolf:5,TrophyFenring:3,FreezeGland:15,WolfFang:30,WolfPelt:100,Onion:250,Coins:2000"),
            ("Kraken", "TrophySerpent:1,Chitin:30,SerpentScale:20,Carrot:500,Cloudberry:500,Coins:3000"),
            ("Surtr", "TrophySurtr:5,Surtrstone:25,CharredBone:30,Sulfur:250,CharcoalResin:250,Coins:4000"),
            ("AshQueen", "TrophyAsksvin:5,TrophyVolture:5,TrophyBlob_Lava:3,SmokePuff:500,FiddleheadFern:500,Vineberry:500,Coins:5000"),
            ("EvaMist", "TrophySeeker:5,TrophyTick:5,Carapace:30,BloodClot:30,QueensJam:100,MushroomMagecap:500,Coins:6000"),
            ("EvaAsh", "TrophyCultist:5,TrophyCharredMelee:5,CharredBone:100,Vineberry:500,Grausten:250,CharcoalResin:500,Coins:7000"),
            ("EvaDeep", "TrophyKrigen:5,TrophyJotunWitch:3,TrophyMoose:5,SealBlubber:100,MooseHide:100,FrozenBranch:50,Lingonberry:500,Kale:250,Coins:8000"),
        };

        private static readonly Dictionary<string, ConfigEntry<string>> ReqBySuffix = new Dictionary<string, ConfigEntry<string>>();
        private static bool _applying;

        internal static void Bind(ConfigFile cfg)
        {
            TrailRecipeConfig.Enable = cfg.Bind(
                "General",
                "Apply trail offering recipe costs",
                true,
                "When true, prep-table trail offering recipes use the requirement lists below (overrides WDB YAML after load).");

            foreach ((string suffix, string defaults) in Offerings)
            {
                string key = $"Cjayride_TrailOffer_{suffix}";
                ConfigEntry<string> entry = cfg.Bind(
                    "Trail offerings",
                    key,
                    defaults,
                    "Comma-separated Item:Amount pairs. Use Coins:#### for coin cost. Example: SpiderFang:20,Honey:500,Coins:1000");

                ReqBySuffix[suffix] = entry;
                entry.SettingChanged += (_, __) =>
                {
                    if (ObjectDB.instance != null)
                    {
                        Apply(ObjectDB.instance);
                    }
                };
            }
        }

        internal static void Apply(ObjectDB db)
        {
            if (!TrailRecipeConfig.Enable.Value || db == null || db.m_recipes == null || _applying)
            {
                return;
            }

            _applying = true;
            try
            {
                EnsureMissingRecipes(db);

                int touched = 0;
                foreach (Recipe recipe in db.m_recipes)
                {
                    if (recipe == null)
                    {
                        continue;
                    }

                    string recipeKey = GetTrailOfferRecipeKey(recipe);
                    if (string.IsNullOrEmpty(recipeKey))
                    {
                        continue;
                    }

                    string suffix = recipeKey.Substring("Cjayride_TrailOffer_".Length);
                    if (!ReqBySuffix.TryGetValue(suffix, out ConfigEntry<string> cfgEntry))
                    {
                        continue;
                    }

                    if (!TryBuildRequirements(db, cfgEntry.Value, out Piece.Requirement[] reqs))
                    {
                        continue;
                    }

                    recipe.m_resources = reqs;
                    recipe.m_enabled = true;
                    if (recipe.m_craftingStation == null)
                    {
                        recipe.m_craftingStation = FindPrepStation(db);
                    }

                    touched++;
                }

                if (touched > 0 && Plugin.Log != null)
                {
                    Plugin.Log.LogInfo($"Trail offering recipes ready: {touched}.");
                }
            }
            finally
            {
                _applying = false;
            }
        }

        private static bool TryBuildRequirements(ObjectDB db, string spec, out Piece.Requirement[] reqs)
        {
            reqs = null;
            if (string.IsNullOrWhiteSpace(spec))
            {
                return false;
            }

            var list = new List<Piece.Requirement>();
            string[] parts = spec.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i].Trim();
                int colon = part.IndexOf(':');
                if (colon <= 0 || colon >= part.Length - 1)
                {
                    Plugin.Log?.LogWarning($"Trail recipe config: skip invalid segment '{part}'.");
                    continue;
                }

                string itemName = part.Substring(0, colon).Trim();
                if (!int.TryParse(part.Substring(colon + 1).Trim(), out int amount) || amount < 0)
                {
                    Plugin.Log?.LogWarning($"Trail recipe config: bad amount in '{part}'.");
                    continue;
                }

                if (amount == 0 && !itemName.Equals("Coins", StringComparison.Ordinal))
                {
                    continue;
                }

                GameObject prefab = db.GetItemPrefab(itemName);
                if (prefab == null)
                {
                    Plugin.Log?.LogWarning($"Trail recipe config: unknown item '{itemName}'.");
                    continue;
                }

                ItemDrop drop = prefab.GetComponent<ItemDrop>();
                if (drop == null)
                {
                    continue;
                }

                var req = new Piece.Requirement
                {
                    m_resItem = drop,
                    m_amount = amount,
                };
                list.Add(req);
            }

            if (list.Count == 0)
            {
                return false;
            }

            reqs = list.ToArray();
            return true;
        }

        private static void EnsureMissingRecipes(ObjectDB db)
        {
            CraftingStation station = FindPrepStation(db);
            foreach ((string suffix, _) in Offerings)
            {
                string itemName = "Cjayride_TrailOffer_" + suffix;
                if (FindExistingRecipe(db, itemName) != null)
                {
                    continue;
                }

                GameObject prefab = db.GetItemPrefab(itemName);
                if (prefab == null)
                {
                    continue;
                }

                ItemDrop drop = prefab.GetComponent<ItemDrop>();
                if (drop == null || !ReqBySuffix.TryGetValue(suffix, out ConfigEntry<string> cfgEntry))
                {
                    continue;
                }

                if (!TryBuildRequirements(db, cfgEntry.Value, out Piece.Requirement[] reqs))
                {
                    continue;
                }

                Recipe recipe = ScriptableObject.CreateInstance<Recipe>();
                recipe.name = itemName;
                recipe.m_item = drop;
                recipe.m_amount = 1;
                recipe.m_enabled = true;
                recipe.m_minStationLevel = 1;
                recipe.m_craftingStation = station;
                recipe.m_resources = reqs;
                db.m_recipes.Add(recipe);
                Plugin.Log?.LogInfo($"Registered missing prep-table recipe for {itemName}.");
            }
        }

        private static Recipe FindExistingRecipe(ObjectDB db, string itemName)
        {
            foreach (Recipe recipe in db.m_recipes)
            {
                if (recipe == null)
                {
                    continue;
                }

                if (GetTrailOfferRecipeKey(recipe) == itemName)
                {
                    return recipe;
                }

                if (recipe.m_item != null && recipe.m_item.gameObject != null
                    && recipe.m_item.gameObject.name == itemName)
                {
                    return recipe;
                }
            }

            return null;
        }

        private static CraftingStation FindPrepStation(ObjectDB db)
        {
            foreach (Recipe recipe in db.m_recipes)
            {
                if (recipe == null || recipe.m_craftingStation == null)
                {
                    continue;
                }

                string stationName = recipe.m_craftingStation.m_name ?? string.Empty;
                string goName = recipe.m_craftingStation.name ?? string.Empty;
                if (stationName.IndexOf("preptable", StringComparison.OrdinalIgnoreCase) >= 0
                    || goName.IndexOf("preptable", StringComparison.OrdinalIgnoreCase) >= 0
                    || stationName.IndexOf("prep table", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return recipe.m_craftingStation;
                }
            }

            return null;
        }

        private static string GetTrailOfferRecipeKey(Recipe recipe)
        {
            const string prefix = "Cjayride_TrailOffer_";
            if (!string.IsNullOrEmpty(recipe.name))
            {
                if (recipe.name.StartsWith(prefix, StringComparison.Ordinal))
                {
                    return recipe.name;
                }

                if (recipe.name.StartsWith("Recipe_", StringComparison.Ordinal)
                    && recipe.name.Length > 7
                    && recipe.name.Substring(7).StartsWith(prefix, StringComparison.Ordinal))
                {
                    return recipe.name.Substring(7);
                }
            }

            ItemDrop item = recipe.m_item;
            if (item != null && item.gameObject != null && item.gameObject.name.StartsWith(prefix, StringComparison.Ordinal))
            {
                return item.gameObject.name;
            }

            return null;
        }
    }

    internal static class TrailRecipeConfig
    {
        internal static ConfigEntry<bool> Enable;
    }

    [HarmonyPatch(typeof(ObjectDB), nameof(ObjectDB.Awake))]
    internal static class TrailRecipeCosts_ObjectDB_Awake
    {
        private static void Postfix(ObjectDB __instance) => TrailRecipeCosts.Apply(__instance);
    }

    [HarmonyPatch(typeof(ObjectDB), "CopyOtherDB")]
    internal static class TrailRecipeCosts_ObjectDB_CopyOtherDB
    {
        private static void Postfix(ObjectDB __instance) => TrailRecipeCosts.Apply(__instance);
    }

    [HarmonyPatch(typeof(ObjectDB), nameof(ObjectDB.UpdateRegisters))]
    internal static class TrailRecipeCosts_ObjectDB_UpdateRegisters
    {
        private static void Postfix(ObjectDB __instance) => TrailRecipeCosts.Apply(__instance);
    }
}