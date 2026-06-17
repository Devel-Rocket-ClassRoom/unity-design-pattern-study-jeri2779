using UnityEngine;

namespace DesignPatterns.StatePattern
{
    public abstract class GroundedState : IState
    {
        protected PlayerController player;
        private Color meshColor;
        public Color MeshColor { get => meshColor; set => meshColor = value; }

        protected GroundedState(PlayerController player, Color color)
        {
            this.player = player;
            meshColor = color;
        }

        public virtual void Enter() { }
        public virtual void Execute() { }
        public virtual void Exit() { }

        protected void JumpStatus()
        {
            if (!player.IsGrounded)
            {
                if (player.CharController.velocity.y > 0)
                    player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.jumpState);
                else
                    player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.fallState);
            }
        }
    }
}
