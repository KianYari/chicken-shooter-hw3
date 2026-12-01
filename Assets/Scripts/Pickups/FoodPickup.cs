using UnityEngine;

namespace ChickenShooter
{
    // A fried drumstick or a burger. Fills the food bar.
    public class FoodPickup : Pickup
    {
        [SerializeField] int foodValue = 1;

        protected override void Apply(PlayerStats stats) => stats.AddFood(foodValue);
    }
}
