using OpsecMod.Content.NPCs;
using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

public class NixChestItem : ModItem
{
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<NixChest>());
        Item.width = 24; Item.height = 24;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Chest)
        .AddIngredient<SourceforgeIngot>(2).AddTile(TileID.WorkBenches).Register();
}
public class DistributionAltarItem : ModItem
{
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<DistributionAltar>());
        Item.width = 40; Item.height = 32;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient<SourceforgeIngot>(12)
        .AddIngredient(ItemID.StoneBlock, 30).AddTile<SourceForgeTile>().Register();
}
public abstract class V13Summon : ModItem
{
    protected abstract int BossType { get; }
    protected abstract int MaterialType { get; }
    public override void SetDefaults()
    {
        Item.width = Item.height = 24; Item.maxStack = 20;
        Item.useStyle = ItemUseStyleID.HoldUp; Item.useTime = Item.useAnimation = 30;
        Item.consumable = true; Item.rare = ItemRarityID.Orange;
    }
    public override bool CanUseItem(Player player) => !NPC.AnyNPCs(BossType);
    public override bool? UseItem(Player player)
    {
        if (player.whoAmI == Main.myPlayer)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: BossType);
            else NPC.SpawnOnPlayer(player.whoAmI, BossType);
        }
        return true;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient(MaterialType, 8)
        .AddTile<DistributionAltar>().Register();
}
public class TorSummon : V13Summon
{
    protected override int BossType => ModContent.NPCType<TorBrowserBoss>();
    protected override int MaterialType => ModContent.ItemType<SourceforgeIngot>();
}
public class GentooSummon : V13Summon
{
    protected override int BossType => ModContent.NPCType<GentooCompilerBoss>();
    protected override int MaterialType => ModContent.ItemType<ArchLinuxBar>();
    public override void AddRecipes() => CreateRecipe().AddIngredient<ArchLinuxBar>(8)
        .AddIngredient<ProtonCore>(3).AddTile<SourceForgeTile>().Register();
}
public class WindowsUpdateSummon : V13Summon
{
    protected override int BossType => ModContent.NPCType<WindowsUpdateBoss>();
    protected override int MaterialType => ModContent.ItemType<ProtonCore>();
}
