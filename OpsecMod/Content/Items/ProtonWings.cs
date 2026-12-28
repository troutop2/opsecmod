using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

[AutoloadEquip(EquipType.Wings)]
public class ProtonWings : ModItem
{
    public override void SetStaticDefaults()
        => ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(120, 6f, 1.5f);

    public override void SetDefaults()
    {
        Item.width = 32;
        Item.height = 32;
        Item.accessory = true;
        Item.rare = ItemRarityID.LightRed;
    }

    public override void AddRecipes() => CreateRecipe().AddIngredient<ProtonCore>(10)
        .AddTile<SourceForgeTile>().Register();
}
