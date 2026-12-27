using Terraria;
using Microsoft.Xna.Framework;
using OpsecMod.Content.Projectiles;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

public class DebianInstallationMediaStick : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 36;
        Item.height = 36;
        Item.DamageType = DamageClass.Melee;
        Item.damage = 15;
        Item.knockBack = 3f;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTime = 22;
        Item.useAnimation = 22;
        Item.UseSound = SoundID.Item1;
        Item.value = Item.buyPrice(silver: 50);
        Item.rare = ItemRarityID.White;
        Item.shoot = ModContent.ProjectileType<DebianMissile>();
        Item.shootSpeed = 8f;
        Item.noMelee = false;
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
        Vector2 velocity, int type, int damage, float knockback)
    {
        if (player.whoAmI == Main.myPlayer)
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
        return false;
    }
}
