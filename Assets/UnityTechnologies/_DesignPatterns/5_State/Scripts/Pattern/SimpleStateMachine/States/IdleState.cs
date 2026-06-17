using UnityEngine;

namespace DesignPatterns.StatePattern
{
    public class IdleState : GroundedState
    {
        public IdleState(PlayerController player) : base(player, Color.white) { }

        public override void Execute()
        {
            JumpStatus();
            WalkStatus();
        }

        private void WalkStatus()
        {
            if (Mathf.Abs(player.CharController.velocity.x) > 0.1f || Mathf.Abs(player.CharController.velocity.z) > 0.1f)
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.walkState);
        }
    }
}
