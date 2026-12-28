using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;
using OpsecMod.Content.Items;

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
        NPC.ai[0]++;
        if (NPC.ai[0] < 60)
        {
            Vector2 goal = player.Center + new Vector2(NPC.Center.X < player.Center.X ? -220 : 220, -100);
            NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.DirectionTo(goal) * 5f, 0.08f);
        }
        else if (NPC.ai[0] == 60)
        {
            NPC.velocity = NPC.DirectionTo(player.Center) * 13f;
            NPC.netUpdate = true;
        }
        else if (NPC.ai[0] >= 100)
        {
            NPC.ai[0] = 0;
            NPC.netUpdate = true;
        }
        NPC.rotation = NPC.velocity.X * 0.025f;
    }
}
