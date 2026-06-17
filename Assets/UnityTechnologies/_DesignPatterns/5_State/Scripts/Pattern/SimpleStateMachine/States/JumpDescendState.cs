using UnityEngine;

namespace DesignPatterns.StatePattern
{
    public class FallState : IState
    {
        private PlayerController player;
        private Color meshColor = Color.cyan;
        public Color MeshColor { get => meshColor; set => meshColor = value; }

        public FallState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            
            
        }

        public void Execute()
        {
            LandStatus();
        }

        private void LandStatus()
        {
            if (player.IsGrounded)
            {
                if (Mathf.Abs(player.CharController.velocity.x) > 0.1f || Mathf.Abs(player.CharController.velocity.z) > 0.1f)
                    player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.walkState);
                else
                    player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.idleState);
            }
        }

        public void Exit()
        {
            
        }
             
    }     
}
 
