using System;
using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace OpsecMod.Content.Biomes;

public class MXLinuxBiome : ModBiome
{
    public override bool IsBiomeActive(Player player)
        => ModContent.GetInstance<MXLinuxBiomeCounts>().StoneCount >= 80;
}

public class MXLinuxBiomeCounts : ModSystem
{
    public int StoneCount { get; private set; }

    public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        => StoneCount = tileCounts[ModContent.TileType<MXStone>()];
}
