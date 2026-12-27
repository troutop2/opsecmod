using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace OpsecMod.Content.Projectiles;

public class DebianMissile : ModProjectile
{
    public override void SetDefaults()
    {
        Projectile.width = 16;
        Projectile.height = 16;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Melee;
        Projectile.penetrate = 1;
        Projectile.timeLeft = 120;
        Projectile.tileCollide = true;
    }

    public override void AI()
    {
        NPC target = null;
        float distance = 320f;
        foreach (NPC npc in Main.ActiveNPCs)
        {
            float d = Vector2.Distance(Projectile.Center, npc.Center);
            if (npc.CanBeChasedBy(Projectile) && d < distance &&
                Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height,
                    npc.position, npc.width, npc.height))
            {
                target = npc;
                distance = d;
            }
        }
        if (target != null)
        {
            Vector2 desired = Projectile.DirectionTo(target.Center) * 8f;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.09f);
        }
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
    }
}
