using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ObjectData;
using OpsecMod.Content.Items;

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
}
