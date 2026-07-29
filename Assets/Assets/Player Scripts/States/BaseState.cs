using UnityEngine;

public abstract class BaseState
{

    protected PlayerController controller;
    protected BaseState(PlayerController Controller)
    {
        controller = Controller;
    }

    public abstract void Enter();

    public abstract void Update();

    public abstract void Fixed();

    public abstract void Exit(BaseState state, float TransitionTime);
}
