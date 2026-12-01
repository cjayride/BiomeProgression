using UnityEngine;

namespace Cjayride.BiomeProgression
{
    internal static class HazardTick
    {
        static float _nextTick;
        static float _nextMessage;

        internal static void Tick()
        {
            if (!Settings.Enabled || Player.m_localPlayer == null)
            {
                return;
            }

            float now = Time.time;
            if (now < _nextTick)
            {
                return;
            }

            float interval = Settings.TickIntervalSeconds.Value;
            if (interval < 0.5f)
            {
                interval = 0.5f;
            }

            _nextTick = now + interval;

            Player player = Player.m_localPlayer;
            if (player.IsDead() || !player.IsOwner())
            {
                return;
            }

            Heightmap.Biome biome = Settings.BiomeAt(player.transform.position);
            if (biome == Heightmap.Biome.DeepNorth
                && Settings.EnableDeepNorthFreeze.Value
                && !Settings.HasKey(player, Settings.DeepNorthKey.Value))
            {
                Apply(player, frost: true);
                MaybeMessage(player, Settings.DeepNorthTickMessage.Value, now);
                return;
            }

            if (biome == Heightmap.Biome.AshLands
                && Settings.EnableAshlandsBurn.Value
                && !Settings.HasKey(player, Settings.AshlandsKey.Value))
            {
                Apply(player, frost: false);
                MaybeMessage(player, Settings.AshlandsTickMessage.Value, now);
            }
        }

        static void MaybeMessage(Player player, string text, float now)
        {
            if (now < _nextMessage)
            {
                return;
            }

            float gap = Settings.MessageIntervalSeconds.Value;
            if (gap < 2f)
            {
                gap = 2f;
            }

            _nextMessage = now + gap;
            Settings.CenterMessage(player, text);
        }

        static void Apply(Player player, bool frost)
        {
            float amount = Settings.DamagePerTick.Value;
            if (amount <= 0f)
            {
                return;
            }

            var hit = new HitData();
            hit.m_point = player.GetCenterPoint();
            hit.m_dir = Vector3.up;
            hit.m_hitType = HitData.HitType.Structural;
            hit.m_blockable = false;
            hit.m_dodgeable = false;
            if (frost)
            {
                hit.m_damage.m_frost = amount;
            }
            else
            {
                hit.m_damage.m_fire = amount;
            }

            player.Damage(hit);
        }
    }
}
