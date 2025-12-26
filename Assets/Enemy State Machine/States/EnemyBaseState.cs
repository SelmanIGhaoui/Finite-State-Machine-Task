using UnityEngine;

public abstract class EnemyBaseState
{
    protected EnemyController enemy;
    protected EnemyStateMachine stateMachine;

    public EnemyBaseState(EnemyController enemy, EnemyStateMachine stateMachine)
    {
        this.enemy = enemy;
        this.stateMachine = stateMachine;
    }

    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void ExitState();
    public abstract void CheckSwitchState();
}
