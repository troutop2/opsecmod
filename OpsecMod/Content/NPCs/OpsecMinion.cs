using Microsoft.Xna.Framework;
using OpsecMod.Content.Items;
using OpsecMod.Content.Projectiles;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.NPCs;

public class OpsecMinion : ModNPC
{
    public override void SetDefaults()
    {
        NPC.width = 34;
        NPC.height = 42;
        NPC.lifeMax = 200;
        NPC.damage = 24;
        NPC.defense = 8;
        NPC.aiStyle = NPCAIStyleID.Fighter;
        AIType = NPCID.Zombie;
        NPC.value = Item.buyPrice(silver: 3);
        NPC.knockBackResist = 0.35f;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
    }

    public override void AI()
    {
        NPC.TargetClosest();
        Player player = Main.player[NPC.target];
        if (!player.active || player.dead || Vector2.Distance(NPC.Center, player.Center) > 480) return;
        NPC.ai[2]++;
        if (NPC.ai[2] < 90) return;
        NPC.ai[2] = 0;
        if (Main.netMode != NetmodeID.MultiplayerClient &&
            Collision.CanHitLine(NPC.position, NPC.width, NPC.height, player.position, player.width, player.height))
        {
            Vector2 velocity = NPC.DirectionTo(player.Center) * 6f + new Vector2(0, -1.5f);
            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity,
                ModContent.ProjectileType<MullvadProjectile>(), 20, 1f, Main.myPlayer);
        }
    }

    public override void ModifyNPCLoot(NPCLoot loot)
        => loot.Add(ItemDropRule.Common(ModContent.ItemType<MullvadFragment>(), 1, 1, 3));

    public override float SpawnChance(NPCSpawnInfo spawnInfo) => 0f;
}
