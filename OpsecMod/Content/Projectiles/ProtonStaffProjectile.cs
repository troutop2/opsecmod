using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Projectiles;

public class ProtonStaffProjectile : ModProjectile
{
    public override void SetDefaults()
    {
        Projectile.width = 16;
        Projectile.height = 16;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Magic;
        Projectile.penetrate = 1;
        Projectile.timeLeft = 180;
    }

    public override void AI()
    {
        Projectile.rotation += 0.12f;
        if (Main.rand.NextBool(3))
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                DustID.PurpleTorch, 0f, 0f, 120, default, 0.8f);
        Lighting.AddLight(Projectile.Center, new Vector3(0.3f, 0.1f, 0.6f));
    }
}
