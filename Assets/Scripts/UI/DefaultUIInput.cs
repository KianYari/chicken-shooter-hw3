using UnityEngine;
using UnityEngine.InputSystem.UI;

namespace ChickenShooter
{
    // Gives the menus the standard Input System UI actions (mouse, keyboard navigation, submit).
    [RequireComponent(typeof(InputSystemUIInputModule))]
    public class DefaultUIInput : MonoBehaviour
    {
        void Awake() => GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }
}
