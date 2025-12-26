using UnityEngine;

public class EnemyIdleState : EnemyBaseState
{
    public EnemyIdleState(EnemyController enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    { }

    public override void CheckSwitchState()
    {
        if (enemy.isAggro)
        {
            stateMachine.SwitchStates(EnemyStates.Aggro);
        }
    }

    public override void EnterState()
    {
        Debug.Log("Entered Idle State");
    }

    public override void ExitState()
    {
        
    }

    public override void UpdateState()
    {
        CheckSwitchState();
    }
}
