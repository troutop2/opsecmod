using Terraria;
using Terraria.ModLoader;
using OpsecMod.Content.Tiles;

namespace OpsecMod.Content.Items;

public class MXLinuxSourceBlock : ModItem
{
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<MXLinuxSourceTile>());
        Item.width = 24;
        Item.height = 24;
    }
}
