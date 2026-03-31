using UnityEngine;
using UnityEngine.AI;

public class MartialArtist : MonoBehaviour
{
    public float sightRange;
    public float attackRange;

    private GameObject target;

    public float health;
    public float attackDamage;
    public float moveSpeed;

    private float attackCooldownTime;
    private float nextCooldownTime;

    public NavMeshAgent _agent;
    public Animator _animator;

    public EnemyStates.States state;

    void Start()
    {
        health = 150f;

        moveSpeed = 6f;

        sightRange = 10f;
        attackRange = 4f;

        attackDamage = 15f;
        attackCooldownTime = .5f;

        _agent = GetComponent<NavMeshAgent>();

        state = EnemyStates.States.Searching;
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
        RaycastHit hit;

        //Debug.Log("Searching..");
        if (Physics.SphereCast(transform.position, 0.5f, transform.forward, out hit, sightRange))
        {
            if (hit.transform.GetComponent<TeamSetter>().team != transform.GetComponent<TeamSetter>().team)
            {
                //Debug.Log($"You're my enemy: {hit.transform.GetComponent<TeamSetter>().team}");
                target = hit.transform.gameObject;
                state = EnemyStates.States.Attacking;
            }
        }
    }
    public void DealDamage(float damageDealt)
    {
        //attack this bih
        if (_agent.remainingDistance <= attackRange && target.activeSelf && Time.time > nextCooldownTime)
        {
            nextCooldownTime = Time.time + attackCooldownTime;
            Debug.Log($"{gameObject.name}: Hiyah!");
            target.GetComponent<IEnemy>().TakeDamage(attackDamage);
            _animator.SetBool("isAttacking", true);
        }
        //if target isnt active (killed brutally), set mode back to searching yippee murder
        else if (!target.activeSelf)
        {
            state = EnemyStates.States.Searching;
            _animator.SetBool("isAttacking", false);
        }
        //if far away GET THE TARGET SET DESTINATION COMMENCE!
        else
        {
            _agent.SetDestination(target.transform.position);
            _animator.SetBool("isAttacking", false);
        }
    }

    public void TakeDamage(float damageTaken)
    {
        Debug.Log($"{gameObject.name}: yeowzas!");

        health -= damageTaken;

        if (health <= 0) gameObject.SetActive(false);
    }
}
