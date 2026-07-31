using UnityEngine;

public class DeadState : BaseState
{
    public DeadState(PlayerController Controller) : base(Controller)
    {
    }

    public override void Enter()
    {

    }
    public override void Fixed()
    {

    }

    public override void Update()
    {

    }

    public override void Exit(BaseState state, float TransitionTime)
    {
        controller.ChangeState(state, TransitionTime);
    }
}
