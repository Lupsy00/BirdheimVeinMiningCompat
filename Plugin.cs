using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

namespace BirdheimVeinMiningCompat
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("hansenbansen.birdheim", BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "lupsy.valheim.birdheimveinminingcompat";
        public const string PluginName = "Birdheim VeinMining Compat";
        public const string PluginVersion = "1.1.0";

        private ConfigEntry<string> _whitelistedGuids;

        private void Awake()
        {
            _whitelistedGuids = Config.Bind(
                "Whitelist",
                "WhitelistedGuids",
                "local.valheim.sharedmining",
                "Comma-separated list of BepInEx plugin GUIDs to add to Birdheim's LoadingGuard.Known whitelist. " +
                "Only add mods you have verified to be compatible with Birdheim's world-loading logic. Changes require a game restart."
            );

            try
            {
                Type guardType = AccessTools.TypeByName("Birdheim.LoadingGuard")
                    ?? AccessTools.TypeByName("LoadingGuard");

                if (guardType == null)
                {
                    Logger.LogWarning("Could not find Birdheim's LoadingGuard class.");
                    return;
                }

                var knownField = AccessTools.Field(guardType, "Known");
                var knownCollection = knownField != null ? knownField.GetValue(null) as ICollection<string> : null;

                if (knownCollection == null)
                {
                    Logger.LogWarning("Could not read the 'Known' field in Birdheim's LoadingGuard.");
                    return;
                }

                string rawGuids = _whitelistedGuids.Value ?? string.Empty;
                string[] entries = rawGuids.Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                int addedCount = 0;
                foreach (string entry in entries)
                {
                    string guid = entry.Trim();
                    if (string.IsNullOrEmpty(guid))
                    {
                        continue;
                    }

                    if (!knownCollection.Contains(guid))
                    {
                        knownCollection.Add(guid);
                        addedCount++;
                        Logger.LogInfo($"Added '{guid}' to Birdheim's LoadingGuard whitelist.");
                    }
                    else
                    {
                        Logger.LogInfo($"'{guid}' is already present in Birdheim's LoadingGuard whitelist.");
                    }
                }

                if (addedCount == 0 && entries.Length == 0)
                {
                    Logger.LogInfo("Whitelist config is empty; no GUIDs were added to Birdheim's LoadingGuard.");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to patch Birdheim's LoadingGuard whitelist: " + ex);
            }
        }
    }
}