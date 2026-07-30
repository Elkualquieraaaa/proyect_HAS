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
        bool IsMoving = controller.GetMoveVector() != Vector2.zero;

        if (IsMoving)
        {
            controller.Animator1.SetLayerWeight(1, 0.7f);
            controller.Animator1.CrossFade("Landing",0.05f,1);
        }
        else
        {
            controller.Animator1.SetLayerWeight(1, 0f);
            controller.Animator1.CrossFade("Landing", 0.05f, 0);
        }

        yield return null;

        int ActualLayer = IsMoving ? 1 : 0;

        yield return new WaitUntil(() =>
        controller.Animator1.GetCurrentAnimatorStateInfo(ActualLayer).IsName("Landing")  && controller.Animator1.GetCurrentAnimatorStateInfo(ActualLayer).normalizedTime >= 1f || controller.GetMoveVector() != Vector2.zero);

        if (controller.Actualstate != this) yield break;


        if (controller.GetMoveVector() != Vector2.zero)
        {
            if (!controller.IsSprinting1)
            {
                Exit(controller.Walk, 0.75f);
                controller.StartCoroutine(controller.ResetLandingLayer());
            }
            else
            {
                Debug.Log("se cambio a RUn en Landing");
                Exit(controller.Run, 0.75f);
                controller.StartCoroutine(controller.ResetLandingLayer());
            }
        }
        else
        {
            Exit(controller.Idle, 0.25f);
        }

    }
}
