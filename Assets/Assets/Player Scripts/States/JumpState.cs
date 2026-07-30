using System.Collections;
using UnityEngine;

public class JumpState : BaseState
{
    public JumpState(PlayerController Controller) : base(Controller)
    {
    }

    public override void Enter()
    {
        controller.Animator1.CrossFade("Jump",controller.TransitionTime1);
    }

    public override void Fixed()
    {
    }

    public override void Update()
    {
        if (controller.Rigid.linearVelocity.y < -0.1)
        {
            Exit(controller.Fall, 0.75f);
        }
    }



    public override void Exit(BaseState state, float TransitionTime)
    {
        controller.ChangeState(state, TransitionTime);
    }
}
