using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using OpsecMod.Content.Items;

namespace OpsecMod.Content.Tiles;

public class SourceForgeTile : ModTile
{
    public override bool RightClick(int i, int j) => CraftingStationInteraction.Open();

    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
        TileObjectData.addTile(Type);
        AdjTiles = new int[] { TileID.Furnaces };
        RegisterItemDrop(ModContent.ItemType<SourceForge>());
        AddMapEntry(new Color(239, 98, 36), CreateMapEntryName());
    }
}
