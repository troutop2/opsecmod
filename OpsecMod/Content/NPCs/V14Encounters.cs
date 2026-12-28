using Microsoft.Xna.Framework;
using OpsecMod.Content.Items;
using OpsecMod.Content.Projectiles;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.NPCs;

[AutoloadBossHead]
public class NixOSWizardKing : ModNPC
{
    public override void SetStaticDefaults() => NPCID.Sets.MPAllowedEnemies[Type] = true;
    public override void SetDefaults()
    {
        NPC.width = 54; NPC.height = 60; NPC.lifeMax = 3200; NPC.damage = 24; NPC.defense = 8;
        NPC.boss = true; NPC.noGravity = true; NPC.noTileCollide = true; NPC.knockBackResist = 0;
        NPC.netAlways = true; NPC.npcSlots = 10; NPC.value = Item.buyPrice(gold: 3);
        NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14;
    }
    public override void AI()
    {
        NPC.TargetClosest();
        Player p = Main.player[NPC.target];
        if (!p.active || p.dead) { NPC.velocity.Y -= 0.1f; NPC.EncourageDespawn(30); return; }
        bool enraged = NPC.life < NPC.lifeMax / 2;
        NPC.ai[0]++;
        NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(p.Center + new Vector2(0, -120)) * 3, 0.04f);
        if (NPC.ai[0] < (enraged ? 75 : 120)) return;
        NPC.ai[0] = 0;
        if (Main.netMode == NetmodeID.MultiplayerClient) return;
        Vector2 goal = p.Center + new Vector2(Main.rand.NextBool() ? -180 : 180, -90);
        if (!Collision.SolidCollision(goal - NPC.Size / 2, NPC.width, NPC.height)) NPC.Center = goal;
        int shots = enraged ? 16 : 12;
        for (int n = 0; n < shots; n++)
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center,
                Vector2.UnitX.RotatedBy(MathHelper.TwoPi * n / shots) * 4,
                ModContent.ProjectileType<NixOSBolt>(), 14, 1, Main.myPlayer);
        int clone = ModContent.NPCType<NixWizardClone>();
        if (NPC.CountNPCS(clone) < 3)
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, clone);
        NPC.netUpdate = true;
    }
    public override void ModifyNPCLoot(NPCLoot loot)
    {
        loot.Add(ItemDropRule.Common(ModContent.ItemType<NixCrystal>(), 1, 8, 14));
        loot.Add(ItemDropRule.Common(ModContent.ItemType<NixStaff>()));
        loot.Add(ItemDropRule.Common(ModContent.ItemType<NixRobes>()));
        loot.Add(ItemDropRule.Common(ModContent.ItemType<NixCrown>()));
    }
}
public class NixWizardClone : V13Creature
{
    public override string Texture => "OpsecMod/Content/NPCs/NixOSWizard";
    public override void SetDefaults()
    {
        NPC.width = 22; NPC.height = 30; NPC.scale = 0.7f; NPC.lifeMax = 35;
        NPC.damage = 12; NPC.defense = 2; NPC.noGravity = true; NPC.noTileCollide = true;
    }
    public override void AI()
    {
        NPC.TargetClosest();
        Player p = Main.player[NPC.target];
        if (p.active && !p.dead) NPC.velocity = NPC.DirectionTo(p.Center) * 3;
        if (!NPC.AnyNPCs(ModContent.NPCType<NixOSWizardKing>())) NPC.EncourageDespawn(10);
    }
}
public class PackageSlime : V13Creature
{
    public override void SetDefaults()
    {
        NPC.CloneDefaults(NPCID.GreenSlime); AIType = NPCID.GreenSlime;
        NPC.lifeMax = 25; NPC.damage = 9; NPC.defense = 2;
    }
    public override float SpawnChance(NPCSpawnInfo s)
        => s.SpawnTileY < Main.worldSurface && !s.PlayerInTown ? 0.08f : 0;
    public override void ModifyNPCLoot(NPCLoot loot)
        => loot.Add(ItemDropRule.Common(ModContent.ItemType<SourceforgeIngot>(), 4, 1, 2));
}
public class NixGuardian : V13Creature
{
    public override void SetDefaults()
    {
        NPC.CloneDefaults(NPCID.Skeleton); AIType = NPCID.Skeleton;
        NPC.lifeMax = 85; NPC.damage = 18; NPC.defense = 14;
    }
    public override float SpawnChance(NPCSpawnInfo s)
        => ModContent.GetInstance<NixRuinCounts>().Nearby && !s.PlayerInTown ? 0.22f : 0;
    public override void ModifyNPCLoot(NPCLoot loot)
        => loot.Add(ItemDropRule.Common(ModContent.ItemType<NixCrystal>(), 2, 1, 2));
}
public class NixMimic : V13Creature
{
    public override void SetDefaults()
    {
        NPC.width = 32; NPC.height = 28; NPC.lifeMax = 100; NPC.damage = 22; NPC.defense = 8;
    }
    public override void FindFrame(int frameHeight)
        => NPC.frame.Y = NPC.ai[0] == 0 ? 0 : (1 + (int)(NPC.frameCounter++ / 8) % 3) * frameHeight;
    public override void AI()
    {
        NPC.TargetClosest();
        Player p = Main.player[NPC.target];
        if (NPC.ai[0] == 0 && Vector2.Distance(NPC.Center, p.Center) < 140)
        { NPC.ai[0] = 1; NPC.netUpdate = true; }
        if (NPC.ai[0] == 0) { NPC.velocity.X *= 0.8f; return; }
        NPC.velocity.X = MathHelper.Clamp(NPC.DirectionTo(p.Center).X * 2.5f, -2.5f, 2.5f);
        if (NPC.velocity.Y == 0 && Main.netMode != NetmodeID.MultiplayerClient && Main.rand.NextBool(35))
            NPC.velocity.Y = -6;
    }
    public override float SpawnChance(NPCSpawnInfo s)
        => ModContent.GetInstance<NixRuinCounts>().Nearby && !s.PlayerInTown ? 0.035f : 0;
    public override void ModifyNPCLoot(NPCLoot loot)
        => loot.Add(ItemDropRule.Common(ModContent.ItemType<NixCrystal>(), 1, 3, 6));
}
public class NixRuinCounts : ModSystem
{
    public bool Nearby { get; private set; }
    public override void TileCountsAvailable(System.ReadOnlySpan<int> counts)
        => Nearby = counts[ModContent.TileType<Tiles.NixStone>()] >= 40;
}
public class MullvadDrone : V13Creature
{
    protected virtual int Shot => ModContent.ProjectileType<MullvadProjectile>();
    public override void SetDefaults()
    {
        NPC.width = 32; NPC.height = 26; NPC.lifeMax = 90; NPC.damage = 16; NPC.defense = 6;
        NPC.noGravity = true; NPC.noTileCollide = true;
    }
    public override void AI()
    {
        NPC.TargetClosest();
        Player p = Main.player[NPC.target];
        if (!p.active || p.dead) return;
        NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(p.Center + new Vector2(0, -100)) * 3, 0.06f);
        if (++NPC.ai[0] < 120) return;
        NPC.ai[0] = 0;
        if (Main.netMode != NetmodeID.MultiplayerClient)
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.DirectionTo(p.Center) * 5,
                Shot, 14, 1, Main.myPlayer);
    }
    public override float SpawnChance(NPCSpawnInfo s) => 0;
}
public class MXGuardian : V13Creature
{
    public override void SetDefaults()
    {
        NPC.CloneDefaults(NPCID.ArmoredSkeleton); AIType = NPCID.ArmoredSkeleton;
        NPC.lifeMax = 280; NPC.damage = 28; NPC.defense = 18;
    }
    public override void ModifyNPCLoot(NPCLoot loot)
        => loot.Add(ItemDropRule.Common(ModContent.ItemType<MullvadFragment>(), 1, 2, 4));
}
public class CompilerDrone : MullvadDrone
{
    protected override int Shot => ModContent.ProjectileType<CompilerPart>();
    public override void SetDefaults() { base.SetDefaults(); NPC.lifeMax = 65; }
}
