namespace ChickenShooter
{
    // One phase of the boss state machine.
    public abstract class BossState
    {
        protected readonly Boss boss;

        // Seconds spent in this state.
        protected float time;

        protected BossState(Boss owner) => boss = owner;

        public virtual void Enter() { }

        public virtual void Tick(float deltaTime) => time += deltaTime;

        public virtual void Exit() { }
    }
}
