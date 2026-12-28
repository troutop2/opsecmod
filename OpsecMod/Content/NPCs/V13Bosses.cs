using Microsoft.Xna.Framework;
using OpsecMod.Content.Items;
using OpsecMod.Content.Projectiles;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.NPCs;

public abstract class V13Boss : ModNPC
{
    protected abstract int Health { get; }
    protected abstract int Attack { get; }
    protected abstract int ShotType { get; }
    protected abstract int LootType { get; }
    public override void SetStaticDefaults() => NPCID.Sets.MPAllowedEnemies[Type] = true;
    public override void SetDefaults()
    {
        NPC.width = NPC.height = 90;
        NPC.lifeMax = Health; NPC.damage = Attack; NPC.defense = 18;
        NPC.boss = true; NPC.noGravity = true; NPC.noTileCollide = true;
        NPC.knockBackResist = 0; NPC.npcSlots = 10; NPC.netAlways = true;
        NPC.value = Item.buyPrice(gold: 8);
        NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14;
    }
    public override void AI()
    {
        NPC.TargetClosest();
        Player p = Main.player[NPC.target];
        if (!p.active || p.dead)
        {
            NPC.velocity.Y -= 0.1f; NPC.EncourageDespawn(30); return;
        }
        NPC.ai[0]++;
        Vector2 goal = p.Center + new Vector2(NPC.Center.X < p.Center.X ? -200 : 200, -100);
        NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(goal) * 5, 0.05f);
        int period = NPC.life < NPC.lifeMax / 2 ? 55 : 90;
        if (NPC.ai[0] < period) return;
        NPC.ai[0] = 0;
        if (Main.netMode != NetmodeID.MultiplayerClient)
        {
            if (this is TorBrowserBoss)
            {
                Vector2 destination = p.Center + new Vector2(Main.rand.NextBool() ? -180 : 180, -90);
                if (!Collision.SolidCollision(destination - NPC.Size / 2, NPC.width, NPC.height))
                    NPC.Center = destination;
            }
            int count = this is WindowsUpdateBoss ? 3 : this is GentooCompilerBoss && NPC.life < NPC.lifeMax / 2 ? 3 : 1;
            for (int n = 0; n < count; n++)
            {
                Vector2 velocity = NPC.DirectionTo(p.Center).RotatedBy((n - (count - 1) / 2f) * 0.2f) * 6;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, ShotType, 22, 1, Main.myPlayer);
            }
            NPC.netUpdate = true;
        }
    }
    public override void ModifyNPCLoot(NPCLoot loot)
        => loot.Add(ItemDropRule.Common(LootType, 1, 4, 8));
}
[AutoloadBossHead]
public class TorBrowserBoss : V13Boss
{
    protected override int Health => 8000;
    protected override int Attack => 30;
    protected override int ShotType => ModContent.ProjectileType<TorPortal>();
    protected override int LootType => ModContent.ItemType<SourceforgeIngot>();
}
[AutoloadBossHead]
public class GentooCompilerBoss : V13Boss
{
    protected override int Health => 14000;
    protected override int Attack => 40;
    protected override int ShotType => ModContent.ProjectileType<CompilerPart>();
    protected override int LootType => ModContent.ItemType<GentooAlloy>();

    public override void AI()
    {
        NPC.TargetClosest();
        Player p = Main.player[NPC.target];
        if (!p.active || p.dead) { NPC.EncourageDespawn(30); return; }
        bool enraged = NPC.life < NPC.lifeMax / 2;
        NPC.ai[0]++;
        float timer = NPC.ai[0];
        bool plated = !enraged && timer >= 120 && timer < 165;
        NPC.defense = plated ? 42 : 18;
        Vector2 goal = p.Center + new Vector2(NPC.Center.X < p.Center.X ? -220 : 220, -100);
        NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(goal) * (enraged ? 7 : 4), 0.05f);
        if (Main.netMode != NetmodeID.MultiplayerClient && (timer == 45 || (enraged && timer == 90)))
        {
            int shots = enraged ? 5 : 2;
            for (int n = 0; n < shots; n++)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center,
                    NPC.DirectionTo(p.Center).RotatedBy((n - (shots - 1) / 2f) * 0.22f) * 6,
                    ShotType, 22, 1, Main.myPlayer);
        }
        if (timer < 180) return;
        NPC.ai[0] = 0;
        int drone = ModContent.NPCType<CompilerDrone>();
        if (Main.netMode != NetmodeID.MultiplayerClient && NPC.CountNPCS(drone) < 4)
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, drone);
        NPC.netUpdate = true;
    }
}
[AutoloadBossHead]
public class WindowsUpdateBoss : V13Boss
{
    protected override int Health => 22000;
    protected override int Attack => 50;
    protected override int ShotType => ModContent.ProjectileType<UpdatePopup>();
    protected override int LootType => ModContent.ItemType<MullvadFragment>();
}
