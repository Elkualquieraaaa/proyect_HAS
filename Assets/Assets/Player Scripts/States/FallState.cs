using UnityEngine;

public class FallState : BaseState
{
    public FallState(PlayerController Controller) : base(Controller)
    {
    }

    public override void Enter()
    {
        controller.Animator1.CrossFade("Fall",controller.TransitionTime1);
    }
    public override void Fixed()
    {
        controller.MovePlayer(controller.GetMoveVector());
    }

    public override void Update()
    {
        if (controller.Rigid.linearVelocity.y < -0.1 && controller.IsGrounded)
        {
            Exit(controller.LandingState, 0.05f);
        }
    }

    public override void Exit(BaseState state, float TransitionTime)
    {
        controller.ChangeState(state,TransitionTime);
    }
}
