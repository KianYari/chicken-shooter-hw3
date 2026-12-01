using System.Collections.Generic;
using UnityEngine;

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
        float diveInterval;
        float diveTimer;
        float time;

        public void Setup(WaveDataSO wave, RoundEntry round)
        {
            slots = FormationLayout.Build(wave.shape, wave.count, wave.columns, wave.spacing);
            halfWidth = 0f;
            foreach (Vector2 slot in slots) halfWidth = Mathf.Max(halfWidth, Mathf.Abs(slot.x));
            swayAmplitude = wave.swayAmplitude;
            swaySpeed = wave.swaySpeed * round.speedMultiplier;
            diveInterval = wave.diveInterval / round.fireRateMultiplier;
            diveTimer = diveInterval;
            time = 0f;
            members.Clear();
        }

        public void Add(Chicken chicken) => members.Add(chicken);

        public Vector2 SlotPosition(int index)
        {
            Rect screen = ScreenBounds.World;

            // A narrow window squeezes the flock and its sway, so every chicken can still be shot.
            float room = screen.width / 2f - 0.5f;
            float squeeze = halfWidth > room ? room / halfWidth : 1f;
            float amplitude = Mathf.Clamp(room - halfWidth * squeeze, 0f, swayAmplitude);

            Vector2 sway = new Vector2(Mathf.Sin(time * swaySpeed) * amplitude, Mathf.Sin(time * swaySpeed * 2f) * 0.15f);
            Vector2 slot = new Vector2(slots[index].x * squeeze, slots[index].y + screen.yMax - topMargin);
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
