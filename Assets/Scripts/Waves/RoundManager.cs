using System;
using System.Collections;
using UnityEngine;

namespace ChickenShooter
{
    // Plays the rounds of one level in order. Everything it spawns comes from the LevelDataSO.
    public class RoundManager : MonoBehaviour
    {
        [SerializeField] LevelDataSO level;
        [SerializeField] FormationController formation;
        [SerializeField] Transform player;
        [SerializeField] float roundIntroTime = 2f;
        [SerializeField] float levelOutroTime = 3.5f;

        public LevelDataSO Level => level;
        public int CurrentRound { get; private set; }
        public Boss ActiveBoss { get; private set; }

        public event Action<int, int> RoundStarted;
        public event Action<Boss> BossStarted;
        public event Action<LevelDataSO> LevelCompleted;
        public event Action GameWon;

        void OnEnable() => GameManager.Instance.Stats.Died += StopLevel;

        void OnDisable() => GameManager.Instance.Stats.Died -= StopLevel;

        IEnumerator Start()
        {
            GameManager game = GameManager.Instance;
            game.Audio.PlayMusic(level.music);

            for (int i = game.TakeStartRound() - 1; i < level.rounds.Length; i++)
            {
                CurrentRound = i + 1;
                game.BeginRound(level, CurrentRound);
                RoundStarted?.Invoke(CurrentRound, level.rounds.Length);
                yield return new WaitForSeconds(roundIntroTime);

                RoundEntry round = level.rounds[i];
                if (round.wave.type == WaveType.Asteroids) yield return SpawnAsteroids(round);
                else yield return formation.Spawn(round.wave, round);

                // The wave is over when nothing dangerous is left.
                yield return new WaitUntil(() => Hazard.Active.Count == 0);

                // The last round ends with the boss.
                if (CurrentRound == level.rounds.Length && level.boss != null) yield return FightBoss();
            }

            game.ClearLevel(level);
            LevelCompleted?.Invoke(level);
            yield return new WaitForSeconds(levelOutroTime);

            if (game.IsLastLevel(level)) GameWon?.Invoke();
            else game.LoadNextLevel(level);
        }

        void StopLevel() => StopAllCoroutines();

        IEnumerator FightBoss()
        {
            yield return new WaitForSeconds(1f);

            ActiveBoss = PoolManager.Instance.Spawn(level.boss.prefab, Vector3.up * 20f, Quaternion.identity);
            ActiveBoss.Begin(level.boss, formation, player);
            BossStarted?.Invoke(ActiveBoss);
            yield return new WaitWhile(() => ActiveBoss.IsAlive);

            // Whatever the boss left behind disappears with it.
            formation.StopAllCoroutines();
            Hazard[] leftovers = new Hazard[Hazard.Active.Count];
            for (int i = 0; i < leftovers.Length; i++) leftovers[i] = Hazard.Active[i];
            foreach (Hazard hazard in leftovers) hazard.Remove();
        }

        IEnumerator SpawnAsteroids(RoundEntry round)
        {
            WaveDataSO wave = round.wave;

            for (int i = 0; i < wave.asteroidCount; i++)
            {
                Rect screen = ScreenBounds.World;
                Vector2 position = new Vector2(UnityEngine.Random.Range(screen.xMin + 1f, screen.xMax - 1f), screen.yMax + 1f);
                float speed = UnityEngine.Random.Range(wave.asteroidSpeed.x, wave.asteroidSpeed.y) * round.speedMultiplier;
                Vector2 velocity = new Vector2(UnityEngine.Random.Range(-0.25f, 0.25f), -1f).normalized * speed;

                PoolManager.Instance.Spawn(wave.asteroidPrefab, position, Quaternion.identity)
                    .Launch(velocity, wave.asteroidHealth * round.healthMultiplier);

                yield return new WaitForSeconds(wave.asteroidInterval / round.fireRateMultiplier);
            }
        }
    }
}
