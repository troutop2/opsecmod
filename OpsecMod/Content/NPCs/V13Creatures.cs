using Microsoft.Xna.Framework;
using OpsecMod.Content.Items;
using OpsecMod.Content.Projectiles;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.NPCs;

public abstract class V13Creature : ModNPC
{
    public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 4;
    public override void FindFrame(int frameHeight)
    {
        NPC.frameCounter += 0.16;
        NPC.frame.Y = (int)NPC.frameCounter % 4 * frameHeight;
    }
}
public class UbuntuSlime : V13Creature
{
    public override void SetDefaults()
    {
        NPC.CloneDefaults(NPCID.BlueSlime);
        AIType = NPCID.BlueSlime;
        NPC.lifeMax = 45; NPC.damage = 12; NPC.defense = 3;
    }
    public override float SpawnChance(NPCSpawnInfo s)
        => s.SpawnTileY < Main.worldSurface && !s.PlayerInTown ? 0.06f : 0f;
    public override void OnKill()
    {
        if (Main.netMode == NetmodeID.MultiplayerClient) return;
        for (int n = 0; n < 2; n++)
            NPC.NewNPC(NPC.GetSource_Death(), (int)NPC.Center.X + n * 12, (int)NPC.Center.Y,
                ModContent.NPCType<SmallUbuntuSlime>());
    }
}
public class SmallUbuntuSlime : V13Creature
{
    public override void SetDefaults()
    {
        NPC.CloneDefaults(NPCID.Pinky);
        AIType = NPCID.Pinky;
        NPC.lifeMax = 18; NPC.damage = 7; NPC.defense = 1;
    }
}
public class DistroHopper : V13Creature
{
    public override void SetDefaults()
    {
        NPC.CloneDefaults(NPCID.Zombie);
        AIType = NPCID.Zombie;
        NPC.lifeMax = 55; NPC.damage = 18; NPC.defense = 5;
    }
    public override void AI()
    {
        if (NPC.velocity.Y == 0 && Main.rand.NextBool(35)) NPC.velocity.Y = -7;
    }
    public override float SpawnChance(NPCSpawnInfo s)
        => s.Player.ZoneSkyHeight ? 0.12f : 0f;
}
public class SystemdSkeleton : V13Creature
{
    public override void SetDefaults()
    {
        NPC.CloneDefaults(NPCID.Skeleton);
        AIType = NPCID.Skeleton;
        NPC.lifeMax = 90; NPC.damage = 22; NPC.defense = 18;
    }
    public override float SpawnChance(NPCSpawnInfo s)
        => s.SpawnTileY > Main.rockLayer && s.SpawnTileY < Main.UnderworldLayer && !s.PlayerInTown ? 0.08f : 0f;
}
public class NixOSWizard : V13Creature
{
    public override void SetDefaults()
    {
        NPC.width = 32; NPC.height = 42; NPC.lifeMax = 110;
        NPC.damage = 20; NPC.defense = 9; NPC.noGravity = true;
        NPC.noTileCollide = true; NPC.knockBackResist = 0.4f;
    }
    public override void AI()
    {
        NPC.TargetClosest();
        Player p = Main.player[NPC.target];
        if (!p.active || p.dead) return;
        Vector2 goal = p.Center + new Vector2(NPC.Center.X < p.Center.X ? -160 : 160, -80);
        NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(goal) * 3, 0.05f);
        if (++NPC.ai[1] >= 160)
        {
            NPC.ai[1] = 0;
            if (Main.netMode != NetmodeID.MultiplayerClient &&
                !Collision.SolidCollision(goal - NPC.Size / 2, NPC.width, NPC.height))
            {
                NPC.Center = goal;
                NPC.netUpdate = true;
            }
        }
        if (++NPC.ai[0] < 100) return;
        NPC.ai[0] = 0;
        if (Main.netMode == NetmodeID.MultiplayerClient) return;
        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(p.Center) * 5,
            ModContent.ProjectileType<NixOSBolt>(), 16, 1, Main.myPlayer);
        NPC.netUpdate = true;
    }
    public override float SpawnChance(NPCSpawnInfo s)
        => s.SpawnTileY > Main.rockLayer && !s.PlayerInTown ? 0.035f : 0f;
    public override void ModifyNPCLoot(NPCLoot loot)
        => loot.Add(ItemDropRule.Common(ModContent.ItemType<NixCrystal>(), 2, 1, 3));
}
public class LinuxPenguin : V13Creature
{
    public override void SetDefaults()
    {
        NPC.CloneDefaults(NPCID.Penguin);
        AIType = NPCID.Penguin;
    }
    public override float SpawnChance(NPCSpawnInfo s)
        => s.Player.ZoneSnow && s.SpawnTileY < Main.worldSurface ? 0.12f : 0f;
}
