using OpsecMod.Content.Projectiles;
using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

public class ProtonStaff : ModItem
{
    public override void SetStaticDefaults() => Item.staff[Type] = true;

    public override void SetDefaults()
    {
        Item.DefaultToStaff(ModContent.ProjectileType<ProtonStaffProjectile>(), 20, 8, 10);
        Item.SetWeaponValues(20, 3f);
        Item.rare = ItemRarityID.LightRed;
    }

    public override void AddRecipes() => CreateRecipe().AddIngredient<ProtonCore>(6)
        .AddTile<SourceForgeTile>().Register();
}
