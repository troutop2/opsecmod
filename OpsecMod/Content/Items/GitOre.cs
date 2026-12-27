using Terraria;
using Terraria.ModLoader;
using OpsecMod.Content.Tiles;

namespace OpsecMod.Content.Items;

public class GitOre : ModItem
{
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<GitOreTile>());
        Item.width = 16;
        Item.height = 16;
        Item.value = Item.buyPrice(copper: 50);
    }
}
