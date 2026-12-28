using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using OpsecMod.Content.Items;

namespace OpsecMod.Content.Tiles;

public abstract class V13SolidTile : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = Main.tileBlockLight[Type] = true;
        Main.tileFrameImportant[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
        TileObjectData.addTile(Type);
        DustType = DustID.Stone;
        HitSound = SoundID.Tink;
        RegisterItemDrop(ItemID.StoneBlock);
        AddMapEntry(new Color(100, 110, 140), CreateMapEntryName());
    }
}
public class NixStone : V13SolidTile { }
public class NixBrick : V13SolidTile
{
    public override void SetStaticDefaults() { base.SetStaticDefaults(); RegisterItemDrop(ItemID.GrayBrick); }
}
public class MXLaboratoryPanel : V13SolidTile { }

public class NixCrystalTile : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
        TileObjectData.addTile(Type);
        RegisterItemDrop(ModContent.ItemType<NixCrystal>());
        AddMapEntry(new Color(145, 95, 230), CreateMapEntryName());
    }
}

public class MXLaboratoryConsole : ModTile
{
    public override bool RightClick(int i, int j) => CraftingStationInteraction.Open();

    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
        TileObjectData.addTile(Type);
        AdjTiles = new[] { (int)TileID.WorkBenches, ModContent.TileType<DistributionAltar>() };
        AddMapEntry(new Color(70, 140, 210), CreateMapEntryName());
    }
}
public class DistributionAltar : ModTile
{
    public override bool RightClick(int i, int j) => CraftingStationInteraction.Open();

    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
        TileObjectData.newTile.Width = 4;
        TileObjectData.newTile.Origin = new Point16(1, 2);
        TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, 4, 0);
        TileObjectData.addTile(Type);
        RegisterItemDrop(ModContent.ItemType<DistributionAltarItem>());
        AddMapEntry(new Color(115, 85, 190), CreateMapEntryName());
    }
}
public class NixChest : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileContainer[Type] = Main.tileFrameImportant[Type] = true;
        Main.tileSpelunker[Type] = true;
        TileID.Sets.BasicChest[Type] = TileID.Sets.IsAContainer[Type] = true;
        TileID.Sets.HasOutlines[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
        TileObjectData.newTile.Origin = new Point16(0, 1);
        TileObjectData.newTile.HookCheckIfCanPlace = new PlacementHook(Chest.FindEmptyChest, -1, 0, true);
        TileObjectData.newTile.HookPostPlaceMyPlayer = new PlacementHook(Chest.AfterPlacement_Hook, -1, 0, false);
        TileObjectData.addTile(Type);
        RegisterItemDrop(ModContent.ItemType<NixChestItem>());
        AddMapEntry(new Color(110, 90, 180), CreateMapEntryName());
    }
    public override LocalizedText DefaultContainerName(int frameX, int frameY) => this.GetLocalization("MapEntry");
    public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
    public override void KillMultiTile(int i, int j, int frameX, int frameY) => Chest.DestroyChest(i, j);
    public override bool RightClick(int i, int j)
    {
        Tile tile = Main.tile[i, j];
        int x = i - tile.TileFrameX / 18 % 2, y = j - tile.TileFrameY / 18 % 2;
        Player p = Main.LocalPlayer;
        p.CloseSign(); p.SetTalkNPC(-1);
        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            if (p.chestX == x && p.chestY == y && p.chest >= 0) p.chest = -1;
            else NetMessage.SendData(MessageID.RequestChestOpen, number: x, number2: y);
        }
        else
        {
            int chest = Chest.FindChest(x, y);
            if (chest >= 0)
            {
                if (p.chest == chest) p.chest = -1;
                else p.OpenChest(x, y, chest);
            }
        }
        SoundEngine.PlaySound(p.chest < 0 ? SoundID.MenuClose : SoundID.MenuOpen);
        Recipe.FindRecipes();
        return true;
    }
    public override void MouseOver(int i, int j)
    {
        Main.LocalPlayer.noThrow = 2;
        Main.LocalPlayer.cursorItemIconEnabled = true;
        Main.LocalPlayer.cursorItemIconID = ModContent.ItemType<NixChestItem>();
    }
}
