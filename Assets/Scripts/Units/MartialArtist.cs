using System;
using UnityEngine;
using UnityEngine.AI;

public class MartialArtist : MonoBehaviour, IEnemy
{
    public float sightRange;
    public float attackRange;

    private GameObject target;

    public float health;
    public float attackDamage;
    public float moveSpeed;

    private float attackCooldownTime;
    private float nextCooldownTime;

    private Collider[] hit = new Collider[100];
    private int index;
    private LayerMask enemyLayer;

    public NavMeshAgent _agent;
    public Animator _animator;
    public GameManager _gameManager;

    public EnemyStates.States state;
    private bool isDead;

    void Start()
    {
        health = 150f;

        moveSpeed = 6f;

        sightRange = 100f;
        attackRange = 1f;

        attackDamage = 15f;
        attackCooldownTime = .5f;

        _agent = GetComponent<NavMeshAgent>();
        index = 0;
        enemyLayer = LayerMask.GetMask("Unit");

        state = EnemyStates.States.Searching;

        _agent.stoppingDistance = attackRange;

        _gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();

        isDead = false;
    }

    void Update()
    {
        _agent.speed = moveSpeed;

        if (_agent.velocity != Vector3.zero)
            _animator.SetBool("isRunning", true);
        else
            _animator.SetBool("isRunning", false);

        switch (state)
        {
            case EnemyStates.States.Searching:
                Search();
                break;
            case EnemyStates.States.Attacking:
                DealDamage(attackDamage);
                break;
        }
    }

    public void Search()
    {
        //i hate any physics detectors so fucking much

        //Debug.Log("Searching..");
        if (Physics.OverlapSphereNonAlloc(transform.position, sightRange, hit, enemyLayer) > 0)
        {
            //Debug.Log($"{gameObject.name}: {hit[index].transform.gameObject.name}");
            if (hit[index].gameObject.GetComponent<TeamSetter>().team == gameObject.GetComponent<TeamSetter>().team)
            {
                index++;
            }
            else
            {
                //Debug.Log($"You're my enemy: {hit.transform.GetComponent<TeamSetter>().team}");
                target = hit[index].transform.gameObject;
                state = EnemyStates.States.Attacking;
            }
        }
    }
    public void DealDamage(float damageDealt)
    {
        _agent.SetDestination(target.transform.position);

        if (_agent.remainingDistance <= _agent.stoppingDistance && !_agent.pathPending && Time.time > nextCooldownTime)
        {
            nextCooldownTime = Time.time + attackCooldownTime;
            //Debug.Log($"{gameObject.name}: Hiyah!");
            target.GetComponent<IEnemy>().TakeDamage(attackDamage);
            _animator.SetBool("isAttacking", true);
        }
        //target is dead, go back to search
        else if (!target.activeSelf)
        {
            _agent.ResetPath();
            state = EnemyStates.States.Searching;
            _animator.SetBool("isAttacking", false);
        }
        else if (_agent.pathPending || _agent.hasPath)
        {
            _animator.SetBool("isAttacking", false);
        }
        
        /*
                //attack this bih
                if (_agent.remainingDistance <= _agent.stoppingDistance && target.activeSelf && Time.time > nextCooldownTime)
                {
                    nextCooldownTime = Time.time + attackCooldownTime;
                    //Debug.Log($"{gameObject.name}: Hiyah!");
                    target.GetComponent<IEnemy>().TakeDamage(attackDamage);
                    _animator.SetBool("isAttacking", true);
                }
                //if target isnt active (killed brutally), set mode back to searching yippee murder. exit code
                else if (!target.activeSelf || _agent.remainingDistance >= _agent.stoppingDistance)
                {
                    _agent.ResetPath();
                    state = EnemyStates.States.Searching;
                    _animator.SetBool("isAttacking", false);
                }
        */
    }

    public void TakeDamage(float damageTaken)
    {
        //Debug.Log($"{gameObject.name}: yeowzas!");

        health -= damageTaken;

        if (health <= 0 && isDead == false)
        {
            Debug.Log($"Death of: {gameObject.name}");

            if (gameObject.GetComponent<TeamSetter>().team == EnemyStates.Teams.team1)
                _gameManager.ReduceNumber(0);
            if (gameObject.GetComponent<TeamSetter>().team == EnemyStates.Teams.team2)
                _gameManager.ReduceNumber(1);

            gameObject.SetActive(false);

            isDead = true;
        }
    }
}
