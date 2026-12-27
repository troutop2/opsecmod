using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

[AutoloadEquip(EquipType.Legs)]
public class ArchLinuxLeggings : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 22;
        Item.height = 20;
        Item.defense = 4;
        Item.rare = ItemRarityID.Blue;
    }
    public override void UpdateEquip(Player player)
    {
        player.GetDamage(DamageClass.Magic) += 0.03f;
        player.moveSpeed += 0.05f;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient<ArchLinuxBar>(10)
        .AddTile<SourceForgeTile>().Register();
}
