namespace OpsecMod.Content.Projectiles;

public class NixStaffBolt : V13Bolt { }
public class ProtonHostileBolt : V13Bolt
{
    protected override bool Hostile => true;
}
