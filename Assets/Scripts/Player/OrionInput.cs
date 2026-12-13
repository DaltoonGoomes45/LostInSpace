using UnityEngine;
using UnityEngine.InputSystem;

namespace LostInSpace.Player
{
    // Input is sampled in Update; button edges remain queued until a physics tick.
    public sealed class OrionInput : MonoBehaviour
    {
        private InputAction move;
        private InputAction climb;
        private InputAction run;
        private InputAction jump;
        public float Horizontal { get; private set; }
        public float Vertical { get; private set; }
        public bool Running { get; private set; }
        public bool JumpHeld { get; private set; }
        private bool jumpQueued;
        private bool suppressJumpUntilRelease;
        private int resetFrame = -1;

        private void Awake()
        {
            move = Axis("Horizontal", "a", "d", "leftArrow", "rightArrow");
            climb = Axis("Vertical", "s", "w", "downArrow", "upArrow");
            run = new InputAction("Run", InputActionType.Button, "<Keyboard>/leftShift");
            jump = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        }

        private static InputAction Axis(string name, string negative, string positive,
            string negativeArrow, string positiveArrow)
        {
            var action = new InputAction(name, InputActionType.Value);
            action.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/" + negative).With("Positive", "<Keyboard>/" + positive);
            action.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/" + negativeArrow).With("Positive", "<Keyboard>/" + positiveArrow);
            return action;
        }

        private void OnEnable() { move.Enable(); climb.Enable(); run.Enable(); jump.Enable(); }
        private void Update()
        {
            Horizontal = move.ReadValue<float>();
            Vertical = climb.ReadValue<float>();
            Running = run.IsPressed();
            if (suppressJumpUntilRelease && !jump.IsPressed() && Time.frameCount > resetFrame)
                suppressJumpUntilRelease = false;
            JumpHeld = !suppressJumpUntilRelease && jump.IsPressed();
            if (!suppressJumpUntilRelease && Time.frameCount > resetFrame)
                jumpQueued |= jump.WasPressedThisFrame();
        }
        public void ClearTransientState()
        {
            Horizontal = Vertical = 0;
            Running = JumpHeld = jumpQueued = false;
            suppressJumpUntilRelease = true;
            resetFrame = Time.frameCount;
        }
        public bool ConsumeJump()
        {
            bool queued = jumpQueued;
            jumpQueued = false;
            return queued;
        }
        private void OnDisable()
        {
            move.Disable(); climb.Disable(); run.Disable(); jump.Disable();
            Horizontal = Vertical = 0f;
            Running = JumpHeld = jumpQueued = false;
        }
        private void OnDestroy() { move.Dispose(); climb.Dispose(); run.Dispose(); jump.Dispose(); }
    }
}
