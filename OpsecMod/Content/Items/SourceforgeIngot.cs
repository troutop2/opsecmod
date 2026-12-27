using Terraria;
using Terraria.ModLoader;
using OpsecMod.Content.Tiles;

namespace OpsecMod.Content.Items;

public class SourceforgeIngot : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 20;
        Item.height = 16;
        Item.maxStack = 9999;
        Item.value = Item.buyPrice(silver: 2);
    }

    public override void AddRecipes() => CreateRecipe()
        .AddIngredient<GitOre>(3)
        .AddTile<SourceForgeTile>()
        .Register();
}
