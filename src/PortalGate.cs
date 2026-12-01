using HarmonyLib;
using UnityEngine;

namespace Cjayride.BiomeProgression
{
    [HarmonyPatch(typeof(TeleportWorld), nameof(TeleportWorld.Teleport))]
    static class PortalGate
    {
        static bool Prefix(TeleportWorld __instance, Player player)
        {
            if (!Settings.Enabled || !Settings.EnablePortalGates.Value || player == null)
            {
                return true;
            }

            if (!__instance.TargetFound())
            {
                return true;
            }

            Vector3 dest = Destination(__instance);
            Heightmap.Biome biome = Settings.BiomeAt(dest);
            if (!Settings.TryPortalKey(biome, out string key))
            {
                return true;
            }

            if (Settings.HasKey(player, key))
            {
                return true;
            }

            string text = Settings.PortalBlockedMessage.Value
                .Replace("{biome}", biome.ToString())
                .Replace("{key}", key);
            Settings.CenterMessage(player, text);
            return false;
        }

        static Vector3 Destination(TeleportWorld portal)
        {
            try
            {
                ZNetView view = portal.m_nview;
                if (view == null)
                {
                    return portal.transform.position;
                }

                ZDO zdo = view.GetZDO();
                if (zdo == null)
                {
                    return portal.transform.position;
                }

                ZDOID id = zdo.GetConnectionZDOID(ZDOExtraData.ConnectionType.Portal);
                if (id == ZDOID.None)
                {
                    return portal.transform.position;
                }

                ZDO dest = ZDOMan.instance.GetZDO(id);
                if (dest == null)
                {
                    return portal.transform.position;
                }

                return dest.GetPosition();
            }
            catch
            {
                return portal.transform.position;
            }
        }
    }
}
