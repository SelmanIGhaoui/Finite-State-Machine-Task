using UnityEngine;

public class EnemyAggroState : EnemyBaseState
{
    private float attackTimer;
    private float exitTime;
    public EnemyAggroState(EnemyController enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    { }

    public override void CheckSwitchState()
    {
        if (exitTime >= 1f)
        {
            stateMachine.SwitchStates(EnemyStates.Idle);
        }
        if(enemy.isMelee)
        {
            stateMachine.SwitchStates(EnemyStates.Attack);
        }
    }

    public override void EnterState()
    {
        attackTimer = 0f;
        Debug.Log("Entered Aggro State");
    }

    public override void ExitState()
    {
        exitTime = 0f;
    }

    public override void UpdateState()
    {
        attackTimer += Time.deltaTime;
        
        if (!enemy.isAggro)
        {
            exitTime += Time.deltaTime;
        }

        if (attackTimer >= enemy.attackCooldown)
        {
            attackTimer = 0f;
            enemy.Shoot();
        }

        CheckSwitchState();
    }
}
