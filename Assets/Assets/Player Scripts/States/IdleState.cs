using UnityEngine;

public class IdleState : BaseState
{
    public IdleState(PlayerController Controller) : base(Controller)
    {
    }

    public override void Enter()
    {
        Debug.Log("Se entro en el estado idle");
        controller.Animator1.CrossFade("Idle",0.05f);
    }
    public override void Fixed()
    {
    }

    public override void Update()
    {
        if (controller.GetMoveVector() != Vector2.zero)
        {
            Exit(controller.Walk);
        }
    }

    public override void Exit(BaseState state)
    {
        controller.ChangeState(state);
    }
}
