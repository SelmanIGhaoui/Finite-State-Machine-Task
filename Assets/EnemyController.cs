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

    private float attackTimer;
    private float aggroTimer; 
    [HideInInspector] public bool isAggro;
    [HideInInspector] public bool isMelee;
    private bool isDead = false;

    private AggroRange aggroRange;

    // STATE MACHINE AND STATES

    private EnemyStateMachine stateMachine;
    public Dictionary<EnemyStates, EnemyBaseState> states;

    private void Awake()
    {
        stateMachine = new(this);
        states = new();

        states.Add(EnemyStates.Idle, new EnemyIdleState(this, stateMachine));
        states.Add(EnemyStates.Aggro, new EnemyAggroState(this, stateMachine));

        stateMachine.currentState = states[EnemyStates.Idle];
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        aggroRange = GetComponentInChildren<AggroRange>();
        attackTimer = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        isAggro = aggroRange.inRange;
        attackTimer += Time.deltaTime;

        stateMachine.currentState.UpdateState();
    }

    public void Attack()
    {
        StartCoroutine(AttackRoutine());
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
        yield return new WaitForSecondsRealtime(0.2f);
        Instantiate(projectilePrefab, projectileSpawnPoint.transform.position, Quaternion.identity);
    }

    private IEnumerator DeathRoutine()
    {
        animator.SetTrigger("Death");
        attackTimer = 0f;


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
    Aggro
}
