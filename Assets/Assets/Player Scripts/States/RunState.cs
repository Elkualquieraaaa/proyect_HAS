using UnityEngine;

public class RunState : BaseState
{
    public RunState(PlayerController Controller) : base(Controller)
    {
    }

    public override void Enter()
    {
        controller.Animator1.CrossFade("RunForward",controller.TransitionTime1);
    }

    public override void Fixed()
    {
        controller.MovePlayer(controller.GetMoveVector());
    }

    public override void Update()
    {
        if (controller.GetMoveVector() == Vector2.zero)
        {
            controller.MovePlayer(controller.GetMoveVector());
            Exit(controller.Idle, 0.05f);
        }

        if (!controller.IsSprinting1)
        {
            Exit(controller.Walk, 0.75f);
        }

        if (!controller.IsGrounded)
        {
            Exit(controller.Fall, 0.75f);
        }
    }

    public override void Exit(BaseState state, float TransitionTime)
    {
        controller.ChangeState(state,TransitionTime);
    }
}
