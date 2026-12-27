using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

[AutoloadEquip(EquipType.Body)]
public class ArchLinuxChestplate : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 26;
        Item.height = 24;
        Item.defense = 6;
        Item.rare = ItemRarityID.Blue;
    }
    public override void UpdateEquip(Player player) => player.GetDamage(DamageClass.Magic) += 0.04f;
    public override void AddRecipes() => CreateRecipe().AddIngredient<ArchLinuxBar>(12)
        .AddTile<SourceForgeTile>().Register();
}
