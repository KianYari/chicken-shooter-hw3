using UnityEngine;

namespace ChickenShooter
{
    // Last phase, below the enrage threshold: faster, shoots at the ship and calls small chickens for help.
    public class EnragedState : BossState
    {
        readonly RoundEntry minionRound;

        float nextShot = 0.8f;
        float summonTimer;
        bool aimedShot;

        public EnragedState(Boss owner) : base(owner) =>
            minionRound = new RoundEntry { wave = owner.Data.minionWave };

        public override void Enter() => summonTimer = 0.5f;

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);
            boss.MoveTowards(boss.PatrolPoint(time, 1.6f), boss.Data.moveSpeed * 2f);
            Shoot();
            Summon(deltaTime);
        }

        // Aimed feathers and wide egg volleys take turns.
        void Shoot()
        {
            if (time < nextShot) return;

            nextShot += boss.Data.enragedInterval;
            aimedShot = !aimedShot;

            if (aimedShot) boss.ThrowFeathers(3, 30f, boss.Player.position - boss.transform.position);
            else boss.ThrowEggs(boss.Data.eggsPerVolley, 110f);
        }

        // A new group comes a while after the last one is gone.
        void Summon(float deltaTime)
        {
            if (boss.Data.minionWave == null || boss.Formation.Remaining > 0) return;

            summonTimer -= deltaTime;
            if (summonTimer > 0f) return;

            summonTimer = boss.Data.summonDelay;
            boss.Formation.StartCoroutine(boss.Formation.Spawn(minionRound.wave, minionRound));
        }
    }
}
