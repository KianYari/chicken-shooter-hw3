namespace ChickenShooter
{
    // Raises the weapon power by one step.
    public class GiftBox : Pickup
    {
        protected override void Apply(PlayerStats stats) => stats.UpgradePower();
    }
}
