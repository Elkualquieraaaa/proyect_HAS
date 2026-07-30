using UnityEngine;

public class IdleState : BaseState
{
    public IdleState(PlayerController Controller) : base(Controller)
    {
    }

    public override void Enter()
    {
        controller.Animator1.CrossFade("Idle", controller.TransitionTime1);
    }

    public override void Fixed()
    {
    }

    public override void Update()
    {
        if (controller.GetMoveVector() != Vector2.zero && !controller.IsSprinting1)
        {
            Exit(controller.Walk, 0.05f);
        }
        else if (controller.GetMoveVector() != Vector2.zero && controller.IsSprinting1)
        {
            Exit(controller.Run, 0.05f);
        }

        if (!controller.IsGrounded)
        {
            Exit(controller.Fall, 0.75f);
        }
    }

    public override void Exit(BaseState state, float TransitionTime)
    {
        controller.ChangeState(state, TransitionTime);
    }
}
