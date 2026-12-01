using UnityEngine;

namespace ChickenShooter
{
    // Second attack: trembles as a warning, rams the place where the ship was,
    // throws energy feathers there and flies back.
    public class ChargeState : BossState
    {
        enum Step { Warn, Strike, Return }

        Step step;
        Vector2 start;
        Vector2 target;

        public ChargeState(Boss owner) : base(owner) { }

        public override void Enter() => start = boss.transform.position;

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);

            switch (step)
            {
                case Step.Warn: Warn(); break;
                case Step.Strike: Strike(); break;
                case Step.Return: Return(); break;
            }
        }

        void Warn()
        {
            boss.transform.position = start + Random.insideUnitCircle * 0.12f;
            if (time < boss.Data.chargeWarning) return;

            Rect screen = ScreenBounds.World;
            Vector2 aim = boss.Player.position;
            target = new Vector2(aim.x, Mathf.Max(aim.y + 0.5f, screen.yMin + 2.2f));
            step = Step.Strike;
        }

        void Strike()
        {
            boss.MoveTowards(target, boss.Data.chargeSpeed);
            if (Vector2.Distance(boss.transform.position, target) > 0.05f) return;

            boss.FeatherRing(boss.Data.feathersPerBurst, 0f);
            CameraShake.Instance.Shake(0.2f);
            step = Step.Return;
        }

        void Return()
        {
            boss.MoveTowards(boss.Home, boss.Data.chargeSpeed * 0.5f);
            if (Vector2.Distance(boss.transform.position, boss.Home) < 0.05f) boss.NextAttack();
        }
    }
}
