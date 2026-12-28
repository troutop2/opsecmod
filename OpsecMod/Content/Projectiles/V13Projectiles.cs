using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Projectiles;

public abstract class V13Bolt : ModProjectile
{
    protected virtual bool Hostile => false;
    protected virtual bool Collide => true;
    protected virtual bool Bounce => false;
    public override void SetDefaults()
    {
        Projectile.width = 18;
        Projectile.height = 18;
        Projectile.friendly = !Hostile;
        Projectile.hostile = Hostile;
        Projectile.DamageType = DamageClass.Magic;
        Projectile.penetrate = 1;
        Projectile.tileCollide = Collide;
        Projectile.timeLeft = 180;
    }
    public override void AI()
    {
        Projectile.rotation += 0.12f;
        if (Main.rand.NextBool(3))
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch);
    }
    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        if (!Bounce) return true;
        if (Projectile.velocity.X != oldVelocity.X) Projectile.velocity.X = -oldVelocity.X;
        if (Projectile.velocity.Y != oldVelocity.Y) Projectile.velocity.Y = -oldVelocity.Y;
        return false;
    }
}
public class GentooWave : V13Bolt
{
    protected override bool Collide => false;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.DamageType = DamageClass.Melee;
        Projectile.penetrate = 3;
        Projectile.width = 32;
        Projectile.height = 24;
    }
}
public class FedoraProjectile : V13Bolt
{
    protected override bool Bounce => true;
    public override void SetDefaults() { base.SetDefaults(); Projectile.penetrate = 3; }
}
public class NixOSBolt : V13Bolt { protected override bool Hostile => true; }
public class TorPortal : V13Bolt
{
    protected override bool Hostile => true;
    protected override bool Collide => false;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = Projectile.height = 40;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 65;
    }
}
public class CompilerPart : V13Bolt { protected override bool Hostile => true; }
public class UpdatePopup : V13Bolt
{
    protected override bool Hostile => true;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 56;
        Projectile.height = 32;
    }
}
public class ArchArrowSplit : ModProjectile
{
    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 12;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Ranged;
        Projectile.aiStyle = ProjAIStyleID.Arrow;
        Projectile.timeLeft = 180;
    }
    public override void AI()
    {
        if (++Projectile.localAI[0] != 15 || Projectile.owner != Main.myPlayer) return;
        for (int side = -1; side <= 1; side += 2)
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center,
                Projectile.velocity.RotatedBy(side * 0.22f), ProjectileID.WoodenArrowFriendly,
                Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
    }
}
