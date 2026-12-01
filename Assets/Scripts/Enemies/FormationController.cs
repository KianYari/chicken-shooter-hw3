using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ChickenShooter
{
    // Moves the whole flock and picks which chicken dives next.
    public class FormationController : MonoBehaviour
    {
        [Tooltip("Distance between the top of the screen and the first row.")]
        [SerializeField] float topMargin = 1.7f;
        [SerializeField] Transform player;

        readonly List<Chicken> members = new List<Chicken>();
        readonly List<Chicken> ready = new List<Chicken>();

        Vector2[] slots;
        float swayAmplitude;
        float swaySpeed;
        float halfWidth;
        float verticalOffset;
        float diveInterval;
        float diveTimer;
        float time;
        int pending;

        // How many chickens of the current wave are still around, including the ones not spawned yet.
        public int Remaining
        {
            get
            {
                int remaining = pending;
                foreach (Chicken chicken in members)
                    if (chicken.isActiveAndEnabled) remaining++;
                return remaining;
            }
        }

        // Brings a whole wave in, one chicken after the other.
        public IEnumerator Spawn(WaveDataSO wave, RoundEntry round)
        {
            Setup(wave, round);
            Vector2[] mirrored = Array.ConvertAll(wave.entryPath, p => new Vector2(-p.x, p.y));

            for (int i = 0; i < wave.count; i++)
            {
                Vector2[] path = wave.mirrorEveryOther && i % 2 == 1 ? mirrored : wave.entryPath;
                Chicken chicken = PoolManager.Instance.Spawn(wave.chickenPrefab, path[0], Quaternion.identity);
                chicken.Spawn(wave, round, this, i, path);
                members.Add(chicken);
                pending--;
                yield return new WaitForSeconds(wave.spawnDelay);
            }
        }

        void Setup(WaveDataSO wave, RoundEntry round)
        {
            slots = FormationLayout.Build(wave.shape, wave.count, wave.columns, wave.spacing);
            halfWidth = 0f;
            foreach (Vector2 slot in slots) halfWidth = Mathf.Max(halfWidth, Mathf.Abs(slot.x));
            swayAmplitude = wave.swayAmplitude;
            verticalOffset = wave.verticalOffset;
            swaySpeed = wave.swaySpeed * round.speedMultiplier;
            diveInterval = wave.diveInterval / round.fireRateMultiplier;
            diveTimer = diveInterval;
            time = 0f;
            members.Clear();
            pending = wave.count;
        }

        public Vector2 SlotPosition(int index)
        {
            Rect screen = ScreenBounds.World;

            // A narrow window squeezes the flock and its sway, so every chicken can still be shot.
            float room = screen.width / 2f - 0.5f;
            float squeeze = halfWidth > room ? room / halfWidth : 1f;
            float amplitude = Mathf.Clamp(room - halfWidth * squeeze, 0f, swayAmplitude);

            Vector2 sway = new Vector2(Mathf.Sin(time * swaySpeed) * amplitude, Mathf.Sin(time * swaySpeed * 2f) * 0.15f);
            Vector2 slot = new Vector2(slots[index].x * squeeze, slots[index].y + screen.yMax - topMargin + verticalOffset);
            return slot + sway;
        }

        void Update()
        {
            if (slots == null) return;

            time += Time.deltaTime;
            diveTimer -= Time.deltaTime;
            if (diveTimer > 0f) return;

            diveTimer = diveInterval;
            if (!player.gameObject.activeInHierarchy) return;

            ready.Clear();
            foreach (Chicken chicken in members)
            {
                if (chicken.isActiveAndEnabled && chicken.CurrentState == Chicken.State.InFormation) ready.Add(chicken);
            }

            if (ready.Count > 0) ready[Random.Range(0, ready.Count)].StartDive(player.position);
        }
    }
}
