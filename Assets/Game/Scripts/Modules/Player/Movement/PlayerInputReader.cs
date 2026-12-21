using UnityEngine;
using UnityEngine.InputSystem;

namespace GDPP3.UJIKOM.Movement
{
    public class PlayerInputReader : MonoBehaviour
    {
        private readonly string MOVE_ACTION_NAME = "Move";
        
        private InputAction _moveAction;
        private Vector2 _moveAxis = Vector2.zero;
        
        public Vector2 MoveAxis { get; private set; }

        private void Awake()
        {
            _moveAction = InputSystem.actions.FindAction(MOVE_ACTION_NAME);
            _moveAction?.Enable();
        }

        private void Update()
        {
            ReadMoveInput();
        }

        private void ReadMoveInput()
        {
            if (_moveAction == null)
            {
                MoveAxis = Vector2.zero;
                return;
            }
            
            MoveAxis = _moveAction.ReadValue<Vector2>();
        }

        private void OnDestroy()
        {
            _moveAction?.Disable();
        }
    }
}
