using UnityEngine;

public abstract class BaseState
{
    protected BaseState()
    {

    }

    public abstract void Enter();

    public abstract void Update();

    public abstract void Fixed();

    public abstract void Exit();
}
