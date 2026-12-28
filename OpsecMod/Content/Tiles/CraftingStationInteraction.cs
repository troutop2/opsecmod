using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace OpsecMod.Content.Tiles;

internal static class CraftingStationInteraction
{
    public static bool Open()
    {
        Main.playerInventory = true;
        Main.recBigList = false;
        SoundEngine.PlaySound(SoundID.MenuOpen);
        Recipe.FindRecipes();
        return true;
    }
}
