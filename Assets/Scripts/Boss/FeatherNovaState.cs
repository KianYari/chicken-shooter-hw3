namespace ChickenShooter
{
    // Heavy attack of the later bosses: rings of feathers, each turned a little further than the last.
    public class FeatherNovaState : BossState
    {
        float nextRing = 0.8f;
        float turn;

        public FeatherNovaState(Boss owner) : base(owner) { }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);
            boss.MoveTowards(boss.Home, boss.Data.moveSpeed * 1.5f);

            if (time >= nextRing)
            {
                nextRing += boss.Data.novaInterval;
                boss.FeatherRing(boss.Data.novaFeathers, turn);
                turn += 180f / boss.Data.novaFeathers;
            }

            if (time >= boss.Data.attackTime) boss.NextAttack();
        }
    }
}
