using Microsoft.Xna.Framework;
using OpsecMod.Common.Systems;
using OpsecMod.Content.NPCs;
using OpsecMod.Content.Projectiles;
using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

public class NixCrystal : ModItem
{
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<NixCrystalTile>());
        Item.width = Item.height = 20; Item.rare = ItemRarityID.Blue;
    }
}
public class NixCrown : V13Summon
{
    protected override int BossType => ModContent.NPCType<NixOSWizardKing>();
    protected override int MaterialType => ModContent.ItemType<NixCrystal>();
    public override void AddRecipes() => CreateRecipe().AddIngredient<NixCrystal>(10)
        .AddTile(TileID.WorkBenches).Register();
}
public class NixStaff : ModItem
{
    public override void SetStaticDefaults() => Item.staff[Type] = true;
    public override void SetDefaults()
    {
        Item.DefaultToStaff(ModContent.ProjectileType<NixStaffBolt>(), 8, 20, 6);
        Item.SetWeaponValues(16, 2);
    }
}
public class NixCompass : ModItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 24; Item.useStyle = ItemUseStyleID.HoldUp;
        Item.useTime = Item.useAnimation = 30;
    }
    public override bool? UseItem(Player player)
    {
        if (player.whoAmI != Main.myPlayer) return true;
        var world = ModContent.GetInstance<ExpansionWorldSystem>();
        if (!world.TryGetNearestIsland(player.Center / 16f, out Point island))
            Main.NewText("No MX island is recorded in this world.");
        else
        {
            float dx = island.X - player.Center.X / 16f;
            float dy = island.Y - player.Center.Y / 16f;
            string direction = System.Math.Abs(dx) < 30 ? "nearby" : dx < 0 ? "west" : "east";
            Main.NewText($"Nearest MX island is {direction}, about {(int)System.Math.Abs(dx)} tiles horizontally and {(int)System.Math.Abs(dy)} tiles {(dy < 0 ? "above" : "below")}.");
        }
        return true;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient<NixCrystal>(12)
        .AddTile<SourceForgeTile>().Register();
}
public class GitPickaxe : ModItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 36; Item.damage = 6; Item.DamageType = DamageClass.Melee;
        Item.pick = 45; Item.useStyle = ItemUseStyleID.Swing; Item.useTime = 14; Item.useAnimation = 20;
        Item.autoReuse = true; Item.UseSound = SoundID.Item1;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient<SourceforgeIngot>(5)
        .AddTile(TileID.Anvils).Register();
}
public class GentooAlloy : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 24; Item.height = 16; Item.maxStack = 9999;
        Item.rare = ItemRarityID.Green; Item.value = Item.sellPrice(silver: 30);
    }
}
public class GentooRepeater : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 40; Item.height = 28; Item.damage = 28; Item.DamageType = DamageClass.Ranged;
        Item.useStyle = ItemUseStyleID.Shoot; Item.useTime = Item.useAnimation = 18;
        Item.noMelee = true; Item.autoReuse = true; Item.UseSound = SoundID.Item5;
        Item.shoot = ProjectileID.WoodenArrowFriendly; Item.shootSpeed = 10; Item.useAmmo = AmmoID.Arrow;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient<GentooAlloy>(10)
        .AddTile<SourceForgeTile>().Register();
}
public class GentooPickaxe : ModItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 40; Item.damage = 25; Item.DamageType = DamageClass.Melee;
        Item.pick = 110; Item.useStyle = ItemUseStyleID.Swing; Item.useTime = 12; Item.useAnimation = 18;
        Item.autoReuse = true; Item.UseSound = SoundID.Item1;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient<GentooAlloy>(12)
        .AddTile<SourceForgeTile>().Register();
}
