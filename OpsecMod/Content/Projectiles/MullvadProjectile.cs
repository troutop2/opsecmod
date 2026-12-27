using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace OpsecMod.Content.Projectiles;

public class MullvadProjectile : ModProjectile
{
    public override void SetDefaults()
    {
        Projectile.width = 18;
        Projectile.height = 18;
        Projectile.hostile = true;
        Projectile.penetrate = 1;
        Projectile.timeLeft = 180;
    }

    public override void AI()
    {
        Projectile.velocity.Y += 0.06f;
        Projectile.rotation += 0.15f;
    }
}
