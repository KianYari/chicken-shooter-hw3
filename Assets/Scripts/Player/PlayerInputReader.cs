using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ChickenShooter
{
    // The only place that talks to the Input System. Bindings live in the Input Actions asset.
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;

        InputActionMap map;
        InputAction move;
        InputAction fire;
        InputAction missile;

        public Vector2 Move => move.ReadValue<Vector2>();
        public bool Firing => fire.IsPressed() || fire.WasPressedThisFrame();

        public event Action MissilePressed;

        void Awake()
        {
            map = actions.FindActionMap("Player", true);
            move = map.FindAction("Move", true);
            fire = map.FindAction("Fire", true);
            missile = map.FindAction("Missile", true);
        }

        void OnEnable()
        {
            missile.performed += OnMissile;
            map.Enable();
        }

        void OnDisable()
        {
            missile.performed -= OnMissile;
            map.Disable();
        }

        void OnMissile(InputAction.CallbackContext context) => MissilePressed?.Invoke();
    }
}
