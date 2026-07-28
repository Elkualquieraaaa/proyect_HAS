using UnityEngine;

public class WalkState : BaseState
{
    public WalkState(PlayerController Controller) : base(Controller)
    {

    }

    public override void Enter()
    {
        controller.Animator1.CrossFade("Walk",0.05f);
    }

    public override void Update()
    {
        if (controller.GetMoveVector() == Vector2.zero)
        {
            controller.MovePlayer(controller.GetMoveVector());
            Exit(controller.Idle);
        }
    }

    public override void Fixed()
    {
        controller.MovePlayer(controller.GetMoveVector());
    }

    public override void Exit(BaseState state)
    {
        controller.ChangeState(state);
    }
}
