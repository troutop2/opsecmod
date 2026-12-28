using Microsoft.Xna.Framework;
using OpsecMod.Content.Projectiles;
using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

public class GentooGreatsword : ModItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 48;
        Item.damage = 32;
        Item.DamageType = DamageClass.Melee;
        Item.knockBack = 5;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTime = Item.useAnimation = 32;
        Item.autoReuse = true;
        Item.UseSound = SoundID.Item1;
        Item.shoot = ModContent.ProjectileType<GentooWave>();
        Item.shootSpeed = 8;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient<SourceforgeIngot>(8)
        .AddIngredient<MullvadFragment>(4).AddTile<SourceForgeTile>().Register();
}
public class FedoraStaff : ModItem
{
    public override void SetStaticDefaults() => Item.staff[Type] = true;
    public override void SetDefaults()
    {
        Item.DefaultToStaff(ModContent.ProjectileType<FedoraProjectile>(), 40, 6, 8);
        Item.SetWeaponValues(18, 2);
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient<SourceforgeIngot>(6)
        .AddTile<SourceForgeTile>().Register();
}
public class UbuntuBoots : ModItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 24;
        Item.accessory = true;
        Item.rare = ItemRarityID.Green;
    }
    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.moveSpeed += 0.15f;
        player.accRunSpeed = 5f;
        if (!hideVisual && player.velocity.Y == 0 && System.Math.Abs(player.velocity.X) > 2 && Main.rand.NextBool(3))
            Dust.NewDust(player.BottomLeft, player.width, 4, DustID.OrangeTorch);
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.SpectreBoots)
        .AddIngredient<SourceforgeIngot>(4).AddTile<SourceForgeTile>().Register();
}
public class KernelBreaker : ModItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 40;
        Item.damage = 18;
        Item.DamageType = DamageClass.Melee;
        Item.pick = 100;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTime = 15;
        Item.useAnimation = 20;
        Item.autoReuse = true;
        Item.UseSound = SoundID.Item1;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient<MullvadFragment>(12)
        .AddTile<SourceForgeTile>().Register();
}
public class ArchLinuxBow : ModItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 36;
        Item.damage = 20;
        Item.DamageType = DamageClass.Ranged;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.useTime = Item.useAnimation = 25;
        Item.noMelee = true;
        Item.autoReuse = true;
        Item.UseSound = SoundID.Item5;
        Item.shoot = ProjectileID.WoodenArrowFriendly;
        Item.shootSpeed = 9;
        Item.useAmmo = AmmoID.Arrow;
    }
    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
        Vector2 velocity, int type, int damage, float knockback)
    {
        if (player.whoAmI == Main.myPlayer)
            Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<ArchArrowSplit>(),
                damage, knockback, player.whoAmI);
        return false;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient<ArchLinuxBar>(12)
        .AddTile<SourceForgeTile>().Register();
}
