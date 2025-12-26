using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    private float attackTimer;
    private float exitTime;
    public EnemyAttackState(EnemyController enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine)
    { }

    public override void CheckSwitchState()
    {
        if (exitTime >= 1f)
        {
            if(enemy.isAggro)
            {
                stateMachine.SwitchStates(EnemyStates.Aggro);
            }
            else
            {
                stateMachine.SwitchStates(EnemyStates.Idle);
            }
            
        }
    }

    public override void EnterState()
    {
        attackTimer = 0f;
        Debug.Log("Entered Attack State");
    }

    public override void ExitState()
    {
        exitTime = 0f;
    }

    public override void UpdateState()
    {
        attackTimer += Time.deltaTime;

        if (!enemy.isMelee)
        {
            exitTime += Time.deltaTime;
        }

        if (attackTimer >= enemy.attackCooldown)
        {
            attackTimer = 0f;
            enemy.Attack();
        }

        CheckSwitchState();
    }
}
