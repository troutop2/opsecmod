using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using OpsecMod.Content.Items;

namespace OpsecMod.Content.Tiles;

public class GitOreTile : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = true;
        Main.tileBlockLight[Type] = true;
        Main.tileFrameImportant[Type] = true;
        Main.tileSpelunker[Type] = true;
        TileID.Sets.Ore[Type] = true;
        Main.tileOreFinderPriority[Type] = 300;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
        TileObjectData.addTile(Type);
        DustType = DustID.Stone;
        HitSound = SoundID.Tink;
        RegisterItemDrop(ModContent.ItemType<GitOre>());
        AddMapEntry(new Color(224, 86, 55), CreateMapEntryName());
    }
}
