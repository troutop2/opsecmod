using OpsecMod.Content.NPCs;
using OpsecMod.Content.Tiles;
using OpsecMod.Content.Items;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace OpsecMod.Common.Systems;

public class ExpansionWorldSystem : ModSystem
{
    private bool pendingEnjoyer;

    public override void ClearWorld() => pendingEnjoyer = false;

    public override void PostWorldGen()
    {
        GenerateGitOre();
        GenerateIsland(Main.maxTilesX / 4);
        GenerateIsland(Main.maxTilesX * 3 / 4);
        pendingEnjoyer = true;
    }

    public override void SaveWorldData(TagCompound tag) => tag["pendingLinuxEnjoyer"] = pendingEnjoyer;
    public override void LoadWorldData(TagCompound tag) => pendingEnjoyer = tag.GetBool("pendingLinuxEnjoyer");

    public override void PostUpdateWorld()
    {
        if (!pendingEnjoyer) return;
        pendingEnjoyer = false;
        int type = ModContent.NPCType<LinuxEnjoyer>();
        if (NPC.AnyNPCs(type)) return;
        NPC.NewNPC(new EntitySource_WorldEvent(), Main.spawnTileX * 16, Main.spawnTileY * 16, type);
    }

    private static void GenerateGitOre()
    {
        int veins = Main.maxTilesX / 18;
        int top = (int)Main.rockLayer;
        int bottom = Main.UnderworldLayer - 25;
        ushort ore = (ushort)ModContent.TileType<GitOreTile>();
        for (int n = 0; n < veins; n++)
        {
            int cx = WorldGen.genRand.Next(100, Main.maxTilesX - 100);
            int cy = WorldGen.genRand.Next(top, bottom);
            int radius = WorldGen.genRand.Next(2, 5);
            for (int x = -radius; x <= radius; x++)
            for (int y = -radius; y <= radius; y++)
            {
                if (x * x + y * y > radius * radius) continue;
                Tile tile = Main.tile[cx + x, cy + y];
                if (tile.HasTile && tile.TileType == TileID.Stone)
                    tile.ResetToType(ore);
            }
        }
    }

    private static void GenerateIsland(int preferredX)
    {
        int maxY = (int)(Main.worldSurface * 0.33);
        int cx = preferredX, floor = 0;
        // Find an empty rectangle in the sky, away from vanilla islands.
        for (int attempt = 0; attempt < 1200; attempt++)
        {
            int x = attempt == 0 ? preferredX :
                WorldGen.genRand.Next(System.Math.Max(50, preferredX - 500),
                    System.Math.Min(Main.maxTilesX - 50, preferredX + 501));
            int y = WorldGen.genRand.Next(55, System.Math.Max(56, maxY));
            bool clear = true;
            for (int xx = x - 45; xx <= x + 39 && clear; xx++)
            for (int yy = y - 29; yy <= y + 16; yy++)
                if (Main.tile[xx, yy].HasTile) { clear = false; break; }
            if (!clear) continue;
            cx = x;
            floor = y;
            break;
        }
        if (floor == 0) return;

        ushort stone = (ushort)ModContent.TileType<MXStone>();
        for (int dx = -36; dx <= 36; dx++)
        {
            float edge = 1f - System.Math.Abs(dx) / 37f;
            int mountain = (int)(25 * System.Math.Pow(edge, 1.35));
            int underside = (int)(13 * System.Math.Sqrt(edge));
            for (int dy = -mountain; dy <= underside; dy++)
                Main.tile[cx + dx, floor + dy].ResetToType(stone);
        }
        // A walkable chamber and entrance through the western slope.
        for (int dx = -37; dx <= 7; dx++)
        for (int dy = -4; dy <= -1; dy++)
            Main.tile[cx + dx, floor + dy].ClearTile();

        PlaceObjectTiles(cx - 3, floor - 2, 2, 2, ModContent.TileType<MXLinuxSourceTile>());
        PlaceObjectTiles(cx + 1, floor - 2, 3, 2, ModContent.TileType<SourceForgeTile>());
        int chest = WorldGen.PlaceChest(cx + 6, floor - 1, (ushort)TileID.Containers);
        if (chest >= 0)
        {
            Main.chest[chest].item[0].SetDefaults(ModContent.ItemType<ArchLinuxBar>());
            Main.chest[chest].item[0].stack = WorldGen.genRand.Next(2, 6);
        }
        GenerateRopeAccess(cx - 38, floor);
    }

    private static void GenerateRopeAccess(int x, int islandFloor)
    {
        int ground = islandFloor + 18;
        while (ground < (int)Main.worldSurface + 100 && !WorldGen.SolidTile(x, ground))
            ground++;
        if (ground >= (int)Main.worldSurface + 100) return;
        int platformY = ground - 2;
        for (int dx = -2; dx <= 1; dx++)
            WorldGen.PlaceTile(x + dx, islandFloor, TileID.Platforms, mute: true, forced: true);
        for (int dx = -4; dx <= 4; dx++)
            WorldGen.PlaceTile(x + dx, platformY, TileID.Platforms, mute: true, forced: true);
        for (int y = islandFloor - 1; y < platformY; y++)
            WorldGen.PlaceTile(x, y, TileID.Rope, mute: true, forced: true);
    }

    private static void PlaceObjectTiles(int x, int y, int width, int height, int type)
    {
        for (int dx = 0; dx < width; dx++)
        for (int dy = 0; dy < height; dy++)
        {
            Tile tile = Main.tile[x + dx, y + dy];
            tile.ResetToType((ushort)type);
            tile.TileFrameX = (short)(dx * 18);
            tile.TileFrameY = (short)(dy * 18);
        }
    }
}
