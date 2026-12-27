using OpsecMod.Content.Projectiles;
using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

[AutoloadEquip(EquipType.Head)]
public class ArchLinuxHellmet : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 24;
        Item.height = 24;
        Item.defense = 3;
        Item.rare = ItemRarityID.Blue;
    }

    public override void UpdateEquip(Player player)
    {
        player.statManaMax2 += 40;
        player.GetDamage(DamageClass.Magic) += 0.08f;
    }

    public override bool IsArmorSet(Item head, Item body, Item legs)
        => body.type == ModContent.ItemType<ArchLinuxChestplate>() &&
           legs.type == ModContent.ItemType<ArchLinuxLeggings>();

    public override void UpdateArmorSet(Player player)
    {
        player.setBonus = "Blue particles damage nearby enemies for 5 damage per tick";
        if (player.whoAmI == Main.myPlayer &&
            player.ownedProjectileCounts[ModContent.ProjectileType<ArchParticleAura>()] == 0)
            Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, Microsoft.Xna.Framework.Vector2.Zero,
                ModContent.ProjectileType<ArchParticleAura>(), 5, 0, player.whoAmI);
    }

    public override void AddRecipes() => CreateRecipe().AddIngredient<ArchLinuxBar>(8)
        .AddTile<SourceForgeTile>().Register();
}
