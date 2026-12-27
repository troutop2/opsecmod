using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.NPCs;

public class BSDGlazer : ModNPC
{
    public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 4;

    public override void FindFrame(int frameHeight)
    {
        NPC.frameCounter += 0.15;
        NPC.frame.Y = (int)NPC.frameCounter % 4 * frameHeight;
    }

    public override void SetDefaults()
    {
        NPC.width = 30;
        NPC.height = 42;
        NPC.damage = 8;
        NPC.defense = 1;
        NPC.lifeMax = 25;
        NPC.aiStyle = NPCAIStyleID.Fighter;
        AIType = NPCID.Zombie;
        NPC.knockBackResist = 0.8f;
        NPC.value = Item.buyPrice(silver: 1);
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
    }

    public override float SpawnChance(NPCSpawnInfo spawnInfo)
        => !Main.dayTime && spawnInfo.SpawnTileY < Main.worldSurface && !spawnInfo.PlayerInTown
            ? 0.025f : 0f;
}
