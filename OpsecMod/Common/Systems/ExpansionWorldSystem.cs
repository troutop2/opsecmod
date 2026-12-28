using OpsecMod.Content.NPCs;
using OpsecMod.Content.Tiles;
using OpsecMod.Content.Items;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace OpsecMod.Common.Systems;

public class ExpansionWorldSystem : ModSystem
{
    private const int IslandRadius = 160;
    private const int MountainHeight = 85;
    private const int IslandDepth = 38;
    private readonly List<Point> islands = new();
    private bool pendingEnjoyer;
    private bool populateIslands;
    private bool discovered;
    private int refillTimer;

    public override void ClearWorld()
    {
        pendingEnjoyer = populateIslands = discovered = false;
        refillTimer = 0;
        islands.Clear();
    }

    public override void PostWorldGen()
    {
        GenerateGitOre();
        GenerateIsland(Main.maxTilesX / 4);
        GenerateIsland(Main.maxTilesX * 3 / 4);
        pendingEnjoyer = true;
        populateIslands = true;
        discovered = true;
    }

    public override void SaveWorldData(TagCompound tag)
    {
        tag["pendingLinuxEnjoyer"] = pendingEnjoyer;
        tag["populateMXIslands"] = populateIslands;
        tag["mxIslandX"] = islands.ConvertAll(p => p.X);
        tag["mxIslandY"] = islands.ConvertAll(p => p.Y);
    }

    public override void LoadWorldData(TagCompound tag)
    {
        pendingEnjoyer = tag.GetBool("pendingLinuxEnjoyer");
        populateIslands = tag.GetBool("populateMXIslands");
        discovered = tag.ContainsKey("mxIslandX");
        islands.Clear();
        if (!discovered) return;
        var xs = tag.GetList<int>("mxIslandX");
        var ys = tag.GetList<int>("mxIslandY");
        for (int n = 0; n < System.Math.Min(xs.Count, ys.Count); n++)
            islands.Add(new Point(xs[n], ys[n]));
    }

    public override void NetSend(BinaryWriter writer)
    {
        writer.Write(islands.Count);
        foreach (Point p in islands) { writer.Write(p.X); writer.Write(p.Y); }
    }

    public override void NetReceive(BinaryReader reader)
    {
        islands.Clear();
        int count = reader.ReadInt32();
        for (int n = 0; n < count; n++) islands.Add(new Point(reader.ReadInt32(), reader.ReadInt32()));
        discovered = true;
    }

    public bool IsNearIsland(Vector2 tilePosition)
    {
        foreach (Point p in islands)
            if (System.Math.Abs(tilePosition.X - p.X) <= IslandRadius + 12 &&
                tilePosition.Y >= p.Y - MountainHeight - 10 && tilePosition.Y <= p.Y + IslandDepth + 10)
                return true;
        return false;
    }

    public bool TryGetNearestIsland(Vector2 position, out Point nearest)
    {
        nearest = default;
        float distance = float.MaxValue;
        foreach (Point p in islands)
        {
            float d = Vector2.DistanceSquared(position, new Vector2(p.X, p.Y));
            if (d < distance) { distance = d; nearest = p; }
        }
        return distance < float.MaxValue;
    }

    public override void PostUpdateWorld()
    {
        if (!discovered) DiscoverExistingIslands();
        if (populateIslands)
        {
            populateIslands = false;
            foreach (Point p in islands) PopulateIsland(p, 32);
        }
        if (++refillTimer >= 600)
        {
            refillTimer = 0;
            foreach (Point p in islands)
            {
                bool nearby = false;
                foreach (Player player in Main.ActivePlayers)
                    if (System.Math.Abs(player.Center.X / 16f - p.X) < IslandRadius + 60 &&
                        System.Math.Abs(player.Center.Y / 16f - p.Y) < MountainHeight + 50)
                        nearby = true;
                if (nearby) PopulateIsland(p, 20);
            }
        }
        if (!pendingEnjoyer) return;
        pendingEnjoyer = false;
        int type = ModContent.NPCType<LinuxEnjoyer>();
        if (NPC.AnyNPCs(type)) return;
        NPC.NewNPC(new EntitySource_WorldEvent(), Main.spawnTileX * 16, Main.spawnTileY * 16, type);
    }

    private void DiscoverExistingIslands()
    {
        discovered = true;
        ushort source = (ushort)ModContent.TileType<MXLinuxSourceTile>();
        int limit = (int)(Main.worldSurface * 0.75);
        for (int x = 45; x < Main.maxTilesX - 45; x++)
        for (int y = 20; y < limit; y++)
        {
            Tile tile = Main.tile[x, y];
            if (!tile.HasTile || tile.TileType != source || tile.TileFrameX != 0 || tile.TileFrameY != 0)
                continue;
            bool natural = false;
            for (int dx = -12; dx <= 12 && !natural; dx++)
            for (int dy = -8; dy <= 8; dy++)
                if (Main.tile[x + dx, y + dy].HasTile &&
                    Main.tile[x + dx, y + dy].TileType == ModContent.TileType<MXStone>())
                { natural = true; break; }
            if (natural) islands.Add(new Point(x + 1, y + 2));
        }
        if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
    }

    private static void PopulateIsland(Point center, int target)
    {
        int count = 0;
        int bsd = ModContent.NPCType<BSDGlazer>(), minion = ModContent.NPCType<OpsecMinion>();
        foreach (NPC npc in Main.ActiveNPCs)
            if ((npc.type == bsd || npc.type == minion) &&
                System.Math.Abs(npc.Center.X / 16f - center.X) < IslandRadius + 12 &&
                System.Math.Abs(npc.Center.Y / 16f - center.Y) < MountainHeight + IslandDepth + 10)
                count++;
        for (int attempt = 0; count < target && attempt < 200; attempt++)
        {
            int x = center.X + Main.rand.Next(-135, 136);
            if (System.Math.Abs(x - center.X) < 20) continue;
            int y = center.Y - MountainHeight - 5;
            while (y < center.Y + 5 && !WorldGen.SolidTile(x, y)) y++;
            if (y >= center.Y + 5 || !WorldGen.SolidTile(x, y)) continue;
            Vector2 spawn = new(x * 16 + 8, y * 16 - 24);
            if (Collision.SolidCollision(new Vector2(x * 16 - 8, y * 16 - 44), 32, 40)) continue;
            bool occupied = false;
            foreach (NPC npc in Main.ActiveNPCs)
                if (Vector2.Distance(npc.Center, spawn) < 48f) occupied = true;
            foreach (Player player in Main.ActivePlayers)
                if (Vector2.Distance(player.Center, new Vector2(x * 16, y * 16)) < 400f)
                    occupied = true;
            if (occupied) continue;
            int index = NPC.NewNPC(new EntitySource_WorldEvent(), x * 16 + 8, y * 16,
                count % 2 == 0 ? bsd : minion);
            if (index >= Main.maxNPCs) break;
            Main.npc[index].netUpdate = true;
            count++;
        }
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

    private void GenerateIsland(int preferredX)
    {
        int maxY = (int)(Main.worldSurface * 0.65);
        int cx = preferredX, floor = 0;
        // Find an empty rectangle in the sky, away from vanilla islands.
        for (int attempt = 0; attempt < 1200; attempt++)
        {
            int x = attempt == 0 ? preferredX :
                WorldGen.genRand.Next(System.Math.Max(190, preferredX - 800),
                    System.Math.Min(Main.maxTilesX - 190, preferredX + 801));
            int y = WorldGen.genRand.Next(115, System.Math.Max(116, maxY));
            bool clear = true;
            for (int xx = x - IslandRadius - 10; xx <= x + IslandRadius + 5 && clear; xx++)
            for (int yy = y - MountainHeight - 12; yy <= y + IslandDepth + 5; yy++)
                if (Main.tile[xx, yy].HasTile) { clear = false; break; }
            if (!clear) continue;
            cx = x;
            floor = y;
            break;
        }
        if (floor == 0)
        {
            ModContent.GetInstance<ExpansionWorldSystem>().Mod.Logger.Warn("Could not find room for an MX island.");
            return;
        }

        ushort stone = (ushort)ModContent.TileType<MXStone>();
        for (int dx = -IslandRadius; dx <= IslandRadius; dx++)
        {
            float edge = 1f - System.Math.Abs(dx) / (IslandRadius + 1f);
            float ridges = 1f + 0.10f * (float)System.Math.Sin(dx * 0.15) *
                (1f - (float)System.Math.Abs(dx) / IslandRadius);
            int mountain = (int)(MountainHeight * System.Math.Pow(edge, 1.25) * ridges);
            int underside = (int)(IslandDepth * System.Math.Sqrt(edge));
            for (int dy = -mountain; dy <= underside; dy++)
                Main.tile[cx + dx, floor + dy].ResetToType(stone);
        }
        // A walkable chamber and entrance through the western slope.
        for (int dx = -IslandRadius; dx <= 20; dx++)
        for (int dy = -5; dy <= -1; dy++)
            Main.tile[cx + dx, floor + dy].ClearTile();

        PlaceObjectTiles(cx - 1, floor - 2, 2, 2, ModContent.TileType<MXLinuxSourceTile>());
        PlaceObjectTiles(cx + 4, floor - 2, 3, 2, ModContent.TileType<SourceForgeTile>());
        PlaceObjectTiles(cx - 36, floor - 2, 3, 2, ModContent.TileType<MXLaboratoryConsole>());
        for (int dx = -40; dx <= -28; dx++)
        for (int dy = -5; dy <= -1; dy++)
            Main.tile[cx + dx, floor + dy].WallType = WallID.GrayBrick;
        // Upper laboratory rooms and connecting shafts.
        for (int dx = -78; dx <= -46; dx++)
        for (int dy = -24; dy <= -10; dy++)
        {
            Tile t = Main.tile[cx + dx, floor + dy];
            t.ClearTile();
            t.WallType = WallID.GrayBrick;
        }
        for (int dx = -51; dx <= -47; dx++)
        for (int dy = -10; dy <= -1; dy++) Main.tile[cx + dx, floor + dy].ClearTile();
        PlaceObjectTiles(cx - 70, floor - 11, 3, 2, ModContent.TileType<MXLaboratoryConsole>());
        for (int dx = 30; dx <= 65; dx++)
        for (int dy = -30; dy <= -17; dy++)
        {
            Tile t = Main.tile[cx + dx, floor + dy];
            t.ClearTile();
            t.WallType = WallID.GrayBrick;
        }
        for (int dx = 33; dx <= 37; dx++)
        for (int dy = -17; dy <= -1; dy++) Main.tile[cx + dx, floor + dy].ClearTile();
        PlaceObjectTiles(cx + 53, floor - 18, 3, 2, ModContent.TileType<MXLaboratoryConsole>());
        foreach (int offset in new[] { -12, 12, 17 })
        {
            int chest = WorldGen.PlaceChest(cx + offset, floor - 1, (ushort)TileID.Containers);
            if (chest >= 0)
            {
                Main.chest[chest].item[0].SetDefaults(ModContent.ItemType<ArchLinuxBar>());
                Main.chest[chest].item[0].stack = WorldGen.genRand.Next(2, 6);
            }
        }
        islands.Add(new Point(cx, floor));
        GenerateRopeAccess(cx - IslandRadius - 2, floor);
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
