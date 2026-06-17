using UnityEngine;

namespace DesignPatterns.StatePattern
{
    public class WalkState : GroundedState
    {
        public WalkState(PlayerController player) : base(player, Color.blue) { }

        public override void Execute()
        {
            JumpStatus();
            IdleStatus();
            SprintStatus();
        }

        private void IdleStatus()
        {
            if (Mathf.Abs(player.CharController.velocity.x) < 0.1f && Mathf.Abs(player.CharController.velocity.z) < 0.1f)
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.idleState);
        }

        private void SprintStatus()
        {
            if (player.PlayerInput.IsSprinting)
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.sprintState);
        }
    }
}
