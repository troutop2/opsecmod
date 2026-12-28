using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;
using OpsecMod.Content.Items;
using OpsecMod.Content.Projectiles;

namespace OpsecMod.Content.NPCs;

[AutoloadBossHead]
public class ProtonVPNBoss : ModNPC
{
    public override void ModifyNPCLoot(NPCLoot loot)
        => loot.Add(ItemDropRule.Common(ModContent.ItemType<ProtonCore>(), 1, 2, 4));

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = 1;
    }

    public override void SetDefaults()
    {
        NPC.width = 64;
        NPC.height = 64;
        NPC.lifeMax = 4500;
        NPC.damage = 35;
        NPC.defense = 12;
        NPC.knockBackResist = 0f;
        NPC.noGravity = true;
        NPC.noTileCollide = true;
        NPC.boss = true;
        NPC.npcSlots = 10;
        NPC.value = Item.buyPrice(gold: 5);
        NPC.HitSound = SoundID.NPCHit4;
        NPC.DeathSound = SoundID.NPCDeath14;
        NPC.netAlways = true;
    }

    public override void AI()
    {
        NPC.TargetClosest();
        Player player = Main.player[NPC.target];
        if (!player.active || player.dead)
        {
            NPC.velocity.Y -= 0.15f;
            NPC.EncourageDespawn(30);
            return;
        }
        bool enraged = NPC.life < NPC.lifeMax / 2;
        int dashTick = enraged ? 40 : 60;
        NPC.ai[0]++;
        if (NPC.ai[0] < dashTick)
        {
            Vector2 goal = player.Center + new Vector2(NPC.Center.X < player.Center.X ? -220 : 220, -100);
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(goal) * 5f, 0.08f);
        }
        else if (NPC.ai[0] == dashTick)
        {
            NPC.velocity = NPC.DirectionTo(player.Center) * (enraged ? 18f : 13f);
            if (enraged && Main.netMode != NetmodeID.MultiplayerClient)
                for (int n = -1; n <= 1; n++)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center,
                        NPC.DirectionTo(player.Center).RotatedBy(n * 0.2f) * 6,
                        ModContent.ProjectileType<ProtonHostileBolt>(), 18, 1, Main.myPlayer);
            NPC.netUpdate = true;
        }
        else if (NPC.ai[0] >= dashTick + 40)
        {
            NPC.ai[0] = 0;
            NPC.netUpdate = true;
        }
        NPC.rotation = NPC.velocity.X * 0.025f;
    }
}
