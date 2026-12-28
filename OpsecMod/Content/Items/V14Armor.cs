using OpsecMod.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OpsecMod.Content.Items;

public abstract class V14Armor : ModItem
{
    protected abstract int Defense { get; }
    protected abstract int Cost { get; }
    protected abstract int Material { get; }
    public override void SetDefaults() { Item.width = 26; Item.height = 24; Item.defense = Defense; Item.rare = ItemRarityID.Green; }
    public override void AddRecipes() => CreateRecipe().AddIngredient(Material, Cost).AddTile<SourceForgeTile>().Register();
}

[AutoloadEquip(EquipType.Head)]
public class DebianHelmet : V14Armor
{
    protected override int Defense => 2;
    protected override int Cost => 6;
    protected override int Material => ModContent.ItemType<SourceforgeIngot>();
    public override void UpdateEquip(Player player) => player.GetDamage(DamageClass.Generic) += 0.01f;
}

[AutoloadEquip(EquipType.Body)]
public class DebianChestplate : V14Armor
{
    protected override int Defense => 4;
    protected override int Cost => 10;
    protected override int Material => ModContent.ItemType<SourceforgeIngot>();
    public override void UpdateEquip(Player player) => player.GetDamage(DamageClass.Generic) += 0.01f;
}

[AutoloadEquip(EquipType.Legs)]
public class DebianLeggings : V14Armor
{
    protected override int Defense => 3;
    protected override int Cost => 8;
    protected override int Material => ModContent.ItemType<SourceforgeIngot>();
    public override void UpdateEquip(Player player) => player.GetDamage(DamageClass.Generic) += 0.01f;
}

[AutoloadEquip(EquipType.Head)]
public class GentooHelmet : V14Armor
{
    protected override int Defense => 5;
    protected override int Cost => 8;
    protected override int Material => ModContent.ItemType<GentooAlloy>();
    public override void UpdateEquip(Player player) => player.GetDamage(DamageClass.Melee) += 0.04f;
    public override bool IsArmorSet(Item head, Item body, Item legs)
        => body.type == ModContent.ItemType<GentooChestplate>() && legs.type == ModContent.ItemType<GentooLeggings>();
    public override void UpdateArmorSet(Player player)
    {
        player.setBonus = "Standing still increases damage by 15%";
        if (player.velocity.LengthSquared() < 0.1f) player.GetDamage(DamageClass.Generic) += 0.15f;
    }
}

[AutoloadEquip(EquipType.Body)]
public class GentooChestplate : V14Armor
{
    protected override int Defense => 7;
    protected override int Cost => 12;
    protected override int Material => ModContent.ItemType<GentooAlloy>();
    public override void UpdateEquip(Player player) => player.GetDamage(DamageClass.Melee) += 0.04f;
}

[AutoloadEquip(EquipType.Legs)]
public class GentooLeggings : V14Armor
{
    protected override int Defense => 6;
    protected override int Cost => 10;
    protected override int Material => ModContent.ItemType<GentooAlloy>();
    public override void UpdateEquip(Player player) => player.GetDamage(DamageClass.Melee) += 0.04f;
}

[AutoloadEquip(EquipType.Body)]
public class NixRobes : V14Armor
{
    protected override int Defense => 4;
    protected override int Cost => 10;
    protected override int Material => ModContent.ItemType<NixCrystal>();
    public override void UpdateEquip(Player player) => player.GetDamage(DamageClass.Magic) += 0.10f;
}
