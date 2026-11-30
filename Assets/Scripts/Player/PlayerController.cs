using UnityEngine;

namespace ChickenShooter
{
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] float speed = 9f;
        [Tooltip("Half size of the ship, kept inside the screen.")]
        [SerializeField] Vector2 halfSize = new Vector2(0.6f, 0.65f);

        PlayerInputReader input;

        void Awake() => input = GetComponent<PlayerInputReader>();

        void Update()
        {
            Vector2 direction = Vector2.ClampMagnitude(input.Move, 1f);
            Vector2 position = (Vector2)transform.position + direction * (speed * Time.deltaTime);

            Rect screen = ScreenBounds.World;
            position.x = Mathf.Clamp(position.x, screen.xMin + halfSize.x, screen.xMax - halfSize.x);
            position.y = Mathf.Clamp(position.y, screen.yMin + halfSize.y, screen.yMax - halfSize.y);
            transform.position = position;
        }
    }
}
