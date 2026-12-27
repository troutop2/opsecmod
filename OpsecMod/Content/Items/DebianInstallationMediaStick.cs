using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

public class DebianInstallationMediaStick : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 36;
        Item.height = 36;
        Item.DamageType = DamageClass.Melee;
        Item.damage = 9;
        Item.knockBack = 3f;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTime = 22;
        Item.useAnimation = 22;
        Item.UseSound = SoundID.Item1;
        Item.value = Item.buyPrice(silver: 50);
        Item.rare = ItemRarityID.White;
    }
}
