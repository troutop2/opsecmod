using System.Collections.Generic;
using OpsecMod.Content.Items;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.NPCs;

[AutoloadHead]
public class LinuxEnjoyer : ModNPC
{
    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = 25;
        NPCID.Sets.ExtraFramesCount[Type] = 9;
        NPCID.Sets.AttackFrameCount[Type] = 4;
        NPCID.Sets.DangerDetectRange[Type] = 0;
    }

    public override void SetDefaults()
    {
        NPC.townNPC = true;
        NPC.friendly = true;
        NPC.width = 24;
        NPC.height = 42;
        NPC.aiStyle = NPCAIStyleID.Passive;
        NPC.damage = 0;
        NPC.defense = 10;
        NPC.lifeMax = 250;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        AnimationType = NPCID.Guide;
    }

    public override bool CanTownNPCSpawn(int numTownNPCs) => true;
    public override List<string> SetNPCNameList() => new() { "Tux", "Sid", "Bashful" };
    public override string GetChat() => Main.rand.Next(3) switch
    {
        0 => "I brought a whole operating system on a stick.",
        1 => "The penguin approves of this house.",
        _ => "I use Linux, in case the shirt was too subtle."
    };
    public override void SetChatButtons(ref string button, ref string button2)
        => button = Lang.inter[28].Value;
    public override void OnChatButtonClicked(bool firstButton, ref string shop)
    {
        if (firstButton) shop = "Shop";
    }
    public override void AddShops()
        => new NPCShop(Type, "Shop").Add<DebianInstallationMediaStick>().Add<ArchLinuxBar>().Register();
}
