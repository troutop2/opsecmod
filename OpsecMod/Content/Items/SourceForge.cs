using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using OpsecMod.Content.Tiles;

namespace OpsecMod.Content.Items;

public class SourceForge : ModItem
{
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<SourceForgeTile>());
        Item.width = 30;
        Item.height = 20;
        Item.value = Item.buyPrice(gold: 1);
    }

    public override void AddRecipes() => CreateRecipe()
        .AddIngredient<SourceforgeIngot>(10)
        .AddIngredient(ItemID.StoneBlock, 20)
        .AddTile(TileID.WorkBenches)
        .Register();
}
