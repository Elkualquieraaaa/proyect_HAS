using UnityEngine;

public class AttackState : BaseState
{
    public AttackState(PlayerController Controller) : base(Controller)
    {
    }

    public override void Enter()
    {
        controller.Animator1.CrossFade("Attack1",controller.TransitionTime1);
    }
    public override void Fixed()
    {
        controller.MovePlayer(Vector2.zero);
    }

    public override void Update()
    {
        if (controller.Animator1.GetCurrentAnimatorStateInfo(0).IsName("Attack1") && controller.Animator1.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Exit(controller.Idle,0.75f);
        }
    }

    public override void Exit(BaseState state, float TransitionTime)
    {
        controller.ChangeState(state,TransitionTime);
    }
}
