using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Projectiles;

public class ArchParticleAura : ModProjectile
{
    public override void SetDefaults()
    {
        Projectile.width = 100;
        Projectile.height = 100;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Magic;
        Projectile.penetrate = -1;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 1;
        Projectile.timeLeft = 2;
        Projectile.hide = true;
    }

    public override void AI()
    {
        Player player = Main.player[Projectile.owner];
        if (!player.active || player.dead ||
            player.armor[0].type != ModContent.ItemType<Items.ArchLinuxHellmet>() ||
            player.armor[1].type != ModContent.ItemType<Items.ArchLinuxChestplate>() ||
            player.armor[2].type != ModContent.ItemType<Items.ArchLinuxLeggings>())
        {
            Projectile.Kill();
            return;
        }
        Projectile.Center = player.Center;
        Projectile.timeLeft = 2;
        for (int i = 0; i < 3; i++)
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                DustID.BlueTorch, 0f, 0f, 100, default, 1.2f);
    }

    public override bool PreDraw(ref Color lightColor) => false;
}
