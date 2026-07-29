using UnityEngine;
using System.Collections;

public class LandingState : BaseState
{
    public LandingState(PlayerController Controller) : base(Controller)
    {
    }

    public override void Enter()
    {
        controller.StartCoroutine(Landing());
    }

    public override void Fixed()
    {
    }

    public override void Update()
    {

    }
    public override void Exit(BaseState state, float TransitionTime)
    {
        controller.ChangeState(state,TransitionTime);
    }

    IEnumerator Landing()
    {
        controller.Animator1.CrossFade("Landing", 0.05f);

        yield return null;


        yield return new WaitUntil(() =>
        controller.Animator1.GetCurrentAnimatorStateInfo(0).IsName("Landing")  && controller.Animator1.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f || controller.GetMoveVector() != Vector2.zero);

        if (controller.Actualstate != this) yield break;

        if (controller.GetMoveVector() != Vector2.zero || !controller.IsSprinting1)
        {
            Exit(controller.Walk, 0.75f);
        }
        if (controller.GetMoveVector() != Vector2.zero || controller.IsSprinting1)
        {
            Exit(controller.Run,0.75f);
        }
        else
        {
            Exit(controller.Idle, 0.25f);
            Debug.Log("se cumplio tiempo de animacion");
        }

    }
}
