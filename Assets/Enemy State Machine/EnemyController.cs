using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private GameObject projectileSpawnPoint;
    [SerializeField] private GameObject projectilePrefab;

    [SerializeField] private int hp;
    [SerializeField] public float attackCooldown;

    private Animator animator;

    [HideInInspector] public bool isAggro;
    [HideInInspector] public bool isMelee;
    private bool isDead = false;

    private AggroRange aggroRange;
    private AttackRange attackRange;
    public Collider2D attackHitbox;

    // STATE MACHINE AND STATES

    private EnemyStateMachine stateMachine;
    public Dictionary<EnemyStates, EnemyBaseState> states;

    private void Awake()
    {
        stateMachine = new(this);
        states = new();

        states.Add(EnemyStates.Idle, new EnemyIdleState(this, stateMachine));
        states.Add(EnemyStates.Aggro, new EnemyAggroState(this, stateMachine));
        states.Add(EnemyStates.Attack, new EnemyAttackState(this, stateMachine));

        stateMachine.currentState = states[EnemyStates.Idle];
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        aggroRange = GetComponentInChildren<AggroRange>();
        attackRange = GetComponentInChildren<AttackRange>();
    }

    void Update()
    {
        isAggro = aggroRange.inRange;
        isMelee = attackRange.inRange;

        stateMachine.currentState.UpdateState();
    }

    public void Attack()
    {
        StartCoroutine(AttackRoutine());
    }

    public void Shoot()
    {
        StartCoroutine(ShootRoutine());
    }

    private void GetHurt()
    {
        
        hp -= 1;
        if (hp <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("Hurt");
        }
    }

    private void Die()
    {
        if (!isDead)
        {
            isDead = true;
            StartCoroutine(DeathRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        
        animator.SetTrigger("Attack");

        yield return new WaitForSecondsRealtime(0.35f);

        attackHitbox.gameObject.SetActive(true);

        yield return new WaitForSecondsRealtime(0.4f);

        attackHitbox.gameObject.SetActive(false);
    }

    private IEnumerator ShootRoutine()
    {
        animator.SetTrigger("Shoot");
        yield return new WaitForSecondsRealtime(0.2f);
        Instantiate(projectilePrefab, projectileSpawnPoint.transform.position, Quaternion.identity);
    }

    private IEnumerator DeathRoutine()
    {
        animator.SetTrigger("Death");

        yield return new WaitForSecondsRealtime(1f);

        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("HitBox"))
        {
            GetHurt();
        }
    }


}

public enum EnemyStates
{
    Idle,
    Aggro,
    Attack
}
