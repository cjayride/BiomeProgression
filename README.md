# Biome Progression

Stops skipping into late biomes on **your** character keys (`Player.HaveUniqueKey`), not the world's `defeated_*` globals.

**Ticks (default on)**
- Deep North without Fader (`defeated_fader`): slow frost damage until you leave or kill Fader.
- Ashlands without Moder (`defeated_dragon`): slow fire damage.

Walking and sailing still work. The tick is the cost.

**Portals (default on)**  
Inbound portal into a biome is blocked until you have that biome's listed key. Default ladder: Elder after Eikthyr, … Queen for Ashlands, **Fader for Deep North**. Meadows is open.

Install the DLL on **client and dedicated server**. Edit `cjayride.BiomeProgression.cfg`.
