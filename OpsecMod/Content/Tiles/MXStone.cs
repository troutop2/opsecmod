using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace OpsecMod.Content.Tiles;

public class MXStone : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = true;
        Main.tileBlockLight[Type] = true;
        Main.tileFrameImportant[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
        TileObjectData.addTile(Type);
        DustType = DustID.Stone;
        HitSound = SoundID.Tink;
        AddMapEntry(new Color(112, 120, 133), CreateMapEntryName());
    }
}
