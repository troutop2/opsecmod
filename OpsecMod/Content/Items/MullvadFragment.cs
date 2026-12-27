using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

public class MullvadFragment : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 18;
        Item.height = 18;
        Item.maxStack = 9999;
        Item.value = Item.sellPrice(silver: 5);
        Item.rare = ItemRarityID.Blue;
    }
}
