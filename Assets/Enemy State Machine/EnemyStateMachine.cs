using UnityEngine;

public class EnemyStateMachine
{
    public EnemyController enemy;
    public EnemyBaseState currentState;

    public EnemyStateMachine(EnemyController enemy)
    {
        this.enemy = enemy;
    }

    public void SwitchStates(EnemyStates newState)
    {
        currentState.ExitState();
        currentState = enemy.states[newState];
        currentState.EnterState();
    }
}
