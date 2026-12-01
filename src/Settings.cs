using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace Cjayride.BiomeProgression
{
    internal static class Settings
    {
        internal static ConfigEntry<bool> EnablePlugin;

        internal static ConfigEntry<bool> EnableDeepNorthFreeze;
        internal static ConfigEntry<string> DeepNorthKey;
        internal static ConfigEntry<bool> EnableAshlandsBurn;
        internal static ConfigEntry<string> AshlandsKey;
        internal static ConfigEntry<float> DamagePerTick;
        internal static ConfigEntry<float> TickIntervalSeconds;
        internal static ConfigEntry<float> MessageIntervalSeconds;

        internal static ConfigEntry<bool> EnablePortalGates;
        internal static ConfigEntry<string> PortalRequiredKeys;

        internal static ConfigEntry<string> DeepNorthTickMessage;
        internal static ConfigEntry<string> AshlandsTickMessage;
        internal static ConfigEntry<string> PortalBlockedMessage;

        static Dictionary<Heightmap.Biome, string> _portalKeys;
        static string _portalKeysRaw;

        internal static void Bind(ConfigFile config)
        {
            EnablePlugin = config.Bind(
                "General",
                "Enable",
                true,
                "Master switch. When false, ticks and portal gates are off.");

            EnableDeepNorthFreeze = config.Bind(
                "Ticks",
                "Enable Deep North freeze",
                true,
                "Slow frost damage in Deep North until this player has the Deep North key (default Fader).");
            DeepNorthKey = config.Bind(
                "Ticks",
                "Deep North unique key",
                "defeated_fader",
                "Personal unique key (Player.HaveUniqueKey). Vanilla Fader is defeated_fader.");
            EnableAshlandsBurn = config.Bind(
                "Ticks",
                "Enable Ashlands burn",
                true,
                "Slow fire damage in Ashlands until this player has the Ashlands key (default Moder).");
            AshlandsKey = config.Bind(
                "Ticks",
                "Ashlands unique key",
                "defeated_dragon",
                "Personal unique key. Vanilla Moder is defeated_dragon.");
            DamagePerTick = config.Bind(
                "Ticks",
                "Damage per tick",
                8f,
                new ConfigDescription("Hit points of frost or fire per interval.", new AcceptableValueRange<float>(1f, 200f)));
            TickIntervalSeconds = config.Bind(
                "Ticks",
                "Tick interval seconds",
                2f,
                new ConfigDescription("Seconds between damage ticks.", new AcceptableValueRange<float>(0.5f, 30f)));
            MessageIntervalSeconds = config.Bind(
                "Ticks",
                "Message interval seconds",
                10f,
                new ConfigDescription("Seconds between center messages while ticking.", new AcceptableValueRange<float>(2f, 120f)));

            EnablePortalGates = config.Bind(
                "Portals",
                "Enable portal gates",
                true,
                "Block inbound portal teleports into biomes this player has not unlocked.");
            PortalRequiredKeys = config.Bind(
                "Portals",
                "Required keys",
                "BlackForest:defeated_eikthyr,Swamp:defeated_gdking,Mountain:defeated_bonemass,Plains:defeated_dragon,Mistlands:defeated_goblinking,Ashlands:defeated_queen,DeepNorth:defeated_fader",
                "Comma list of Biome:uniqueKey. Destination biome is checked on the arriving player. Meadows needs no key.");

            DeepNorthTickMessage = config.Bind(
                "Messages",
                "Deep North tick",
                "The Deep North rejects you until Fader falls.",
                "Shown while freeze ticks apply.");
            AshlandsTickMessage = config.Bind(
                "Messages",
                "Ashlands tick",
                "Ashlands fire burns you until Moder falls.",
                "Shown while burn ticks apply.");
            PortalBlockedMessage = config.Bind(
                "Messages",
                "Portal blocked",
                "You cannot portal into {biome} until you have {key}.",
                "Placeholders: {biome} {key}.");
        }

        internal static bool Enabled => EnablePlugin != null && EnablePlugin.Value;

        internal static bool TryPortalKey(Heightmap.Biome biome, out string key)
        {
            key = null;
            if (biome == Heightmap.Biome.Meadows || biome == Heightmap.Biome.None)
            {
                return false;
            }

            EnsurePortalMap();
            return _portalKeys.TryGetValue(biome, out key) && !string.IsNullOrWhiteSpace(key);
        }

        static void EnsurePortalMap()
        {
            string raw = PortalRequiredKeys != null ? PortalRequiredKeys.Value : "";
            if (_portalKeys != null && raw == _portalKeysRaw)
            {
                return;
            }

            _portalKeysRaw = raw;
            _portalKeys = new Dictionary<Heightmap.Biome, string>();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return;
            }

            string[] parts = raw.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string piece = parts[i].Trim();
                int colon = piece.IndexOf(':');
                if (colon <= 0 || colon >= piece.Length - 1)
                {
                    continue;
                }

                string biomeName = piece.Substring(0, colon).Trim();
                string key = piece.Substring(colon + 1).Trim();
                if (TryParseBiome(biomeName, out Heightmap.Biome biome))
                {
                    _portalKeys[biome] = key;
                }
            }
        }

        internal static bool TryParseBiome(string name, out Heightmap.Biome biome)
        {
            biome = Heightmap.Biome.None;
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            name = name.Replace(" ", "").Replace("_", "");
            if (name.Equals("DeepNorth", StringComparison.OrdinalIgnoreCase)
                || name.Equals("Deepnorth", StringComparison.OrdinalIgnoreCase))
            {
                biome = Heightmap.Biome.DeepNorth;
                return true;
            }

            if (name.Equals("Ashlands", StringComparison.OrdinalIgnoreCase)
                || name.Equals("AshLands", StringComparison.OrdinalIgnoreCase))
            {
                biome = Heightmap.Biome.AshLands;
                return true;
            }

            if (name.Equals("BlackForest", StringComparison.OrdinalIgnoreCase)
                || name.Equals("Forest", StringComparison.OrdinalIgnoreCase))
            {
                biome = Heightmap.Biome.BlackForest;
                return true;
            }

            return Enum.TryParse(name, true, out biome) && biome != Heightmap.Biome.None;
        }

        internal static bool HasKey(Player player, string key)
        {
            if (player == null || string.IsNullOrEmpty(key))
            {
                return true;
            }

            try
            {
                return player.HaveUniqueKey(key);
            }
            catch (Exception)
            {
                return false;
            }
        }

        internal static Heightmap.Biome BiomeAt(Vector3 pos)
        {
            try
            {
                return Heightmap.FindBiome(pos);
            }
            catch (Exception)
            {
            }

            return Heightmap.Biome.None;
        }

        internal static void CenterMessage(Player player, string text)
        {
            if (player == null || !player.IsOwner() || string.IsNullOrEmpty(text))
            {
                return;
            }

            try
            {
                player.Message(MessageHud.MessageType.Center, text);
            }
            catch (Exception)
            {
            }
        }
    }
}
