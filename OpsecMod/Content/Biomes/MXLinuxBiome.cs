using OpsecMod.Common.Systems;
using Terraria;
using Terraria.ModLoader;

namespace OpsecMod.Content.Biomes;

public class MXLinuxBiome : ModBiome
{
    public override bool IsBiomeActive(Player player)
        => ModContent.GetInstance<ExpansionWorldSystem>().IsNearIsland(player.Center / 16f);
}
