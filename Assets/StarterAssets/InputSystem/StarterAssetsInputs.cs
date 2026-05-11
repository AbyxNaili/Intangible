using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
    public class StarterAssetsInputs : MonoBehaviour
    {
        [Header("Character Input Values")]
        public Vector2 move;
        public Vector2 look;
        public bool jump;
        public bool sprint;
        public bool phase;
        public bool dash;
        public bool crouch;
        public bool interact;
        public bool shoot;
        public bool suicide;
        public bool MapPosterCheat;

        [Header("Movement Settings")]
        public bool analogMovement;

        [Header("Mouse Cursor Settings")]
        public bool cursorLocked = true;
        public bool cursorInputForLook = true;

#if ENABLE_INPUT_SYSTEM
        public void OnMove(InputValue value)
        {
            if (PauseManager.isPaused)
            {
                LookInput(Vector2.zero);
                return;
            }
            MoveInput(value.Get<Vector2>());
        }

        public void OnLook(InputValue value)
        {
            if (PauseManager.isPaused)
            {
                LookInput(Vector2.zero);
                return;
            }
            if (cursorInputForLook)
            {
                LookInput(value.Get<Vector2>());
            }
        }

        public void OnJump(InputValue value)
        {
            JumpInput(value.isPressed);
        }

        public void OnSprint(InputValue value)
        {
            SprintInput(value.isPressed);
        }

        public void OnPhase(InputValue value)
        {
            PhaseInput(value.isPressed);
        }

        public void OnDash(InputValue value)
        {
            DashInput(value.isPressed);
        }

        public void OnCrouch(InputValue value)
        {
            CrouchInput(value.isPressed);
        }
        public void OnInteract(InputValue value)
        {
            InteractInput(value.isPressed);
        }
        public void OnPause(InputValue value)
        {
            Pause(value.isPressed);
        }

        public void OnMapPosterCheat(InputValue value)
        {
            MapPosterCheatInput(value.isPressed);
        }

#endif


        public void MoveInput(Vector2 newMoveDirection)
        {
            move = newMoveDirection;
        }

        public void LookInput(Vector2 newLookDirection)
        {
            look = newLookDirection;
        }

        public void JumpInput(bool newJumpState)
        {
            jump = newJumpState;
        }

        public void SprintInput(bool newSprintState)
        {
            sprint = newSprintState;
        }

        public void PhaseInput(bool newPhaseState)
        {
            phase = newPhaseState;
        }

        public void DashInput(bool newDashState)
        {
            dash = newDashState;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            SetCursorState(cursorLocked);
        }

        private void SetCursorState(bool newState)
        {
            Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.None;
        }

        public void CrouchInput(bool newCrouchState)
        {
            crouch = newCrouchState;
        }

        public void InteractInput(bool newState)
        {
            interact = newState;
        }

        public void AllowCursor()
        {
            cursorLocked = false;
            cursorInputForLook = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        public void LockCursor()
        {
            cursorLocked = true;
            cursorInputForLook = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        private void Pause(bool pause)
        {
            if (pause)
            {
                //LevelUI.Instance.Pause();
            }
        }

        public void OnShoot(InputValue value)
        {
            ShootInput(value.isPressed);
        }

        public void ShootInput(bool newShootState)
        {
            shoot = newShootState;
        }

        public void OnSuicide(InputValue value)
        {
            SuicideInput(value.isPressed);
        }        
        public void SuicideInput(bool newSuicideState)
        {
            suicide = newSuicideState;
        }

        public void MapPosterCheatInput(bool newState)
        {
            MapPosterCheat = newState;
        }
    }

}