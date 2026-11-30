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
        float amplitude;
        float swaySpeed;
        float diveInterval;
        float diveTimer;
        float time;

        public void Setup(WaveDataSO wave, RoundEntry round)
        {
            slots = FormationLayout.Build(wave.shape, wave.count, wave.columns, wave.spacing);
            // On narrow screens the sway shrinks so the flock stays visible.
            float widest = 0f;
            foreach (Vector2 slot in slots) widest = Mathf.Max(widest, Mathf.Abs(slot.x));
            float room = ScreenBounds.World.width / 2f - widest - 0.5f;
            amplitude = Mathf.Clamp(room, 0f, wave.swayAmplitude);
            swaySpeed = wave.swaySpeed * round.speedMultiplier;
            diveInterval = wave.diveInterval / round.fireRateMultiplier;
            diveTimer = diveInterval;
            time = 0f;
            members.Clear();
        }

        public void Add(Chicken chicken) => members.Add(chicken);

        public Vector2 SlotPosition(int index)
        {
            float top = ScreenBounds.World.yMax - topMargin;
            Vector2 sway = new Vector2(Mathf.Sin(time * swaySpeed) * amplitude, Mathf.Sin(time * swaySpeed * 2f) * 0.15f);
            return slots[index] + new Vector2(0f, top) + sway;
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
