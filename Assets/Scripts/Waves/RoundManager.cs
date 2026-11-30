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
        [SerializeField] float roundIntroTime = 2f;
        [SerializeField] float levelOutroTime = 3.5f;

        public LevelDataSO Level => level;
        public int CurrentRound { get; private set; }

        public event Action<int, int> RoundStarted;
        public event Action<LevelDataSO> LevelCompleted;

        void OnEnable() => GameManager.Instance.Stats.Died += StopLevel;

        void OnDisable() => GameManager.Instance.Stats.Died -= StopLevel;

        IEnumerator Start()
        {
            for (int i = 0; i < level.rounds.Length; i++)
            {
                CurrentRound = i + 1;
                RoundStarted?.Invoke(CurrentRound, level.rounds.Length);
                yield return new WaitForSeconds(roundIntroTime);

                RoundEntry round = level.rounds[i];
                if (round.wave.type == WaveType.Asteroids) yield return SpawnAsteroids(round);
                else yield return SpawnChickens(round);

                // The round ends when nothing dangerous is left.
                yield return new WaitUntil(() => Hazard.Active.Count == 0);
            }

            LevelCompleted?.Invoke(level);
            yield return new WaitForSeconds(levelOutroTime);
            GameManager.Instance.CompleteLevel(level);
        }

        void StopLevel() => StopAllCoroutines();

        IEnumerator SpawnChickens(RoundEntry round)
        {
            WaveDataSO wave = round.wave;
            formation.Setup(wave, round);
            Vector2[] mirrored = Array.ConvertAll(wave.entryPath, p => new Vector2(-p.x, p.y));

            for (int i = 0; i < wave.count; i++)
            {
                Vector2[] path = wave.mirrorEveryOther && i % 2 == 1 ? mirrored : wave.entryPath;
                Chicken chicken = PoolManager.Instance.Spawn(wave.chickenPrefab, path[0], Quaternion.identity);
                chicken.Spawn(wave, round, formation, i, path);
                formation.Add(chicken);
                yield return new WaitForSeconds(wave.spawnDelay);
            }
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
