using UnityEngine;

namespace ChickenShooter
{
    // Flies in from above the screen. Cannot be hurt yet.
    public class EnterState : BossState
    {
        public EnterState(Boss owner) : base(owner) { }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);
            boss.MoveTowards(boss.Home, boss.Data.moveSpeed);
            if (Vector2.Distance(boss.transform.position, boss.Home) < 0.05f) boss.NextAttack();
        }
    }
}
