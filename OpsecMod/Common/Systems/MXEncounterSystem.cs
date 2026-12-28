using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpsecMod.Content.Biomes;
using OpsecMod.Content.NPCs;
using Terraria;
using Terraria.ModLoader;

namespace OpsecMod.Common.Systems;

public class MXSpawnRules : GlobalNPC
{
    public override void EditSpawnPool(System.Collections.Generic.IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
    {
        if (!ModContent.GetInstance<MXLinuxBiome>().IsBiomeActive(spawnInfo.Player))
            return;
        if (!ModContent.GetInstance<ExpansionWorldSystem>().IsNearIsland(
            new Vector2(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY)))
            return;
        pool.Clear();
        pool[ModContent.NPCType<BSDGlazer>()] = 0.35f;
        pool[ModContent.NPCType<OpsecMinion>()] = 0.30f;
        pool[ModContent.NPCType<MullvadDrone>()] = 0.20f;
        pool[ModContent.NPCType<MXGuardian>()] = 0.15f;
    }

    public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
    {
        if (ModContent.GetInstance<MXLinuxBiome>().IsBiomeActive(player))
        {
            spawnRate = Math.Min(spawnRate, 60);
            maxSpawns = Math.Max(maxSpawns, 10);
        }
    }

}

public class MXEncounterSystem : ModSystem
{
    public override void PostDrawInterface(SpriteBatch spriteBatch)
    {
        if (Main.gameMenu || Main.LocalPlayer == null || !Main.LocalPlayer.active) return;
        int index = NPC.FindFirstNPC(ModContent.NPCType<ProtonVPNBoss>());
        if (index < 0) return;
        float distance = Vector2.Distance(Main.LocalPlayer.Center, Main.npc[index].Center);
        float strength = Main.npc[index].life < Main.npc[index].lifeMax / 2 ? 0.95f : 0.8f;
        float opacity = MathHelper.Clamp(1f - distance / 1000f, 0f, 1f) * strength;
        if (opacity <= 0f) return;
        Texture2D cover = ModContent.Request<Texture2D>("OpsecMod/Assets/ScreenCover").Value;
        spriteBatch.Draw(cover, new Rectangle(0, 0, (int)(Main.screenWidth / Main.UIScale),
            (int)(Main.screenHeight / Main.UIScale)), Color.White * opacity);
    }
}
