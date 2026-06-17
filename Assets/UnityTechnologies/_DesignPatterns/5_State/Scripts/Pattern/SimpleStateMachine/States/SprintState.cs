using UnityEngine;

namespace DesignPatterns.StatePattern
{
    public class SprintState : GroundedState
    {
        private float originalSpeed;
        private float sprintSpeed = 2f;

        public SprintState(PlayerController player) : base(player, Color.yellow) { }

        public override void Enter()
        {
            originalSpeed = player.MoveSpeed;
            player.MoveSpeed = originalSpeed * sprintSpeed;
        }

        public override void Execute()
        {
            JumpStatus();
            StopStatus();
            SprintReleaseStatus();
        }

        private void StopStatus()
        {
            if (Mathf.Abs(player.CharController.velocity.x) < 0.1f && Mathf.Abs(player.CharController.velocity.z) < 0.1f)
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.walkState);
        }

        private void SprintReleaseStatus()
        {
            if (!player.PlayerInput.IsSprinting)
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.walkState);
        }

        public override void Exit()
        {
            player.MoveSpeed = originalSpeed;
        }
    }
}
