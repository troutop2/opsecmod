using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ObjectData;
using OpsecMod.Content.Items;
using OpsecMod.Content.NPCs;
using Terraria.ID;

namespace OpsecMod.Content.Tiles;

public class MXLinuxSourceTile : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
        TileObjectData.addTile(Type);
        RegisterItemDrop(ModContent.ItemType<MXLinuxSourceBlock>());
        AddMapEntry(new Color(205, 210, 219), CreateMapEntryName());
    }

    public override void KillMultiTile(int i, int j, int frameX, int frameY)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient ||
            NPC.AnyNPCs(ModContent.NPCType<ProtonVPNBoss>())) return;
        int player = Player.FindClosest(new Vector2(i * 16, j * 16), 16, 16);
        if (player >= 0 && Main.player[player].active)
            NPC.SpawnOnPlayer(player, ModContent.NPCType<ProtonVPNBoss>());
    }
}
