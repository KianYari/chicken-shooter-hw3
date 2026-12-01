namespace ChickenShooter
{
    // First attack: patrols the top of the screen and rains clusters of eggs.
    public class EggStormState : BossState
    {
        float nextVolley = 0.6f;

        public EggStormState(Boss owner) : base(owner) { }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);
            boss.MoveTowards(boss.PatrolPoint(time, 0.9f), boss.Data.moveSpeed * 1.5f);

            if (time >= nextVolley)
            {
                nextVolley += boss.Data.eggInterval;
                boss.ThrowEggs(boss.Data.eggsPerVolley, 80f);
            }

            if (time >= boss.Data.attackTime) boss.NextAttack();
        }
    }
}
