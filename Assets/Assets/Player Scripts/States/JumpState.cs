using System.Collections;
using UnityEngine;

public class JumpState : BaseState
{
    public JumpState(PlayerController Controller) : base(Controller)
    {
    }

    public override void Enter()
    {
        Debug.Log("Se entro en el estado Jump");
        controller.Animator1.CrossFade("Jump", 0.05f);
    }

    public override void Fixed()
    {
    }

    public override void Update()
    {

        if (controller.Rigid.linearVelocity.y < -0.1f && controller.IsGrounded)
        {
            Debug.Log("toco el suelo");
            controller.StartCoroutine(Landing());
        }
    }

    IEnumerator Landing()
    {
        controller.Animator1.CrossFade("Landing", 0.05f);

        yield return null;
        AnimatorStateInfo info = controller.Animator1.GetCurrentAnimatorStateInfo(0);


        yield return new WaitForSeconds(info.length);

        Exit(controller.Idle);
    }

    public override void Exit(BaseState state)
    {
        controller.ChangeState(state);
    }
}
