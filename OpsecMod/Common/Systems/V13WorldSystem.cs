using OpsecMod.Content.Items;
using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Common.Systems;

public class V13WorldSystem : ModSystem
{
    public override void PostWorldGen()
    {
        for (int n = 0; n < Main.maxTilesX / 1200; n++) GenerateRuin();
        for (int n = 0; n < 3; n++) GenerateAltar();
    }

    private static void GenerateRuin()
    {
        const int width = 56, height = 20;
        for (int attempt = 0; attempt < 1500; attempt++)
        {
            int x = WorldGen.genRand.Next(150, Main.maxTilesX - 150);
            int y = WorldGen.genRand.Next((int)Main.rockLayer + 30, Main.UnderworldLayer - 70);
            bool safe = true;
            for (int dx = 0; dx < width && safe; dx++)
            for (int dy = 0; dy < height; dy++)
            {
                Tile t = Main.tile[x + dx, y + dy];
                if (t.LiquidAmount > 0 || (t.HasTile && t.TileType != TileID.Stone &&
                    t.TileType != TileID.Dirt && t.TileType != ModContent.TileType<GitOreTile>()))
                { safe = false; break; }
            }
            if (!safe) continue;
            for (int dx = 0; dx < width; dx++)
            for (int dy = 0; dy < height; dy++)
            {
                Tile t = Main.tile[x + dx, y + dy];
                if (dx < 2 || dx >= width - 2 || dy < 2 || dy >= height - 2)
                    t.ResetToType((ushort)ModContent.TileType<NixStone>());
                else if (dy == height - 3 || (dx == 28 && dy < height - 7))
                    t.ResetToType((ushort)ModContent.TileType<NixBrick>());
                else t.ClearTile();
                t.WallType = WallID.Stone;
            }
            foreach (int offset in new[] { 6, 39 })
            {
                int chestX = x + offset, chestY = y + height - 4;
                if (WorldGen.PlaceObject(chestX, chestY, ModContent.TileType<NixChest>(), mute: true))
                {
                    int chest = Chest.FindChest(chestX, chestY - 1);
                    if (chest >= 0)
                    {
                        Main.chest[chest].item[0].SetDefaults(ModContent.ItemType<NixCrystal>());
                        Main.chest[chest].item[0].stack = WorldGen.genRand.Next(3, 7);
                        Main.chest[chest].item[1].SetDefaults(ModContent.ItemType<SourceforgeIngot>());
                        Main.chest[chest].item[1].stack = WorldGen.genRand.Next(2, 5);
                    }
                }
            }
            for (int dx = 3; dx < width - 3; dx += 5)
            {
                Tile t = Main.tile[x + dx, y + height - 4];
                t.ResetToType((ushort)ModContent.TileType<NixCrystalTile>());
            }
            return;
        }
    }

    private static void GenerateAltar()
    {
        for (int attempt = 0; attempt < 500; attempt++)
        {
            int x = WorldGen.genRand.Next(150, Main.maxTilesX - 150);
            int y = (int)(Main.worldSurface * 0.55);
            while (y < Main.worldSurface + 20 && !WorldGen.SolidTile(x, y)) y++;
            if (y >= Main.worldSurface + 20) continue;
            bool flat = true;
            for (int dx = -1; dx <= 2 && flat; dx++)
            {
                if (!WorldGen.SolidTile(x + dx, y)) flat = false;
                for (int dy = 1; dy <= 3; dy++)
                    if (Main.tile[x + dx, y - dy].HasTile || Main.tile[x + dx, y - dy].LiquidAmount > 0) flat = false;
            }
            if (flat && WorldGen.PlaceObject(x, y - 1, ModContent.TileType<DistributionAltar>(), mute: true)) return;
        }
    }
}
