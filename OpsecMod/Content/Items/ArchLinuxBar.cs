using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

public class ArchLinuxBar : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 22;
        Item.height = 16;
        Item.maxStack = 9999;
        Item.value = Item.buyPrice(silver: 40);
        Item.rare = ItemRarityID.Blue;
    }
}
