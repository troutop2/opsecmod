using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

public class ProtonShield : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 32;
        Item.height = 32;
        Item.accessory = true;
        Item.defense = 4;
        Item.rare = ItemRarityID.LightRed;
    }

    public override void AddRecipes() => CreateRecipe().AddIngredient<ProtonCore>(4)
        .AddTile<SourceForgeTile>().Register();
}
