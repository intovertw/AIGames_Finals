using UnityEngine;
using UnityEngine.AI;

public class Archer : MonoBehaviour, IEnemy
{
    public float sightRange;

    float health;
    float attackDamage;
    float moveSpeed;

    public NavMeshAgent _agent;

    public EnemyStates.States state;

    void Start()
    {
        moveSpeed = 4f;
        sightRange = 30f;

        _agent = GetComponent<NavMeshAgent>();

        state = EnemyStates.States.Searching;
    }

    void Update()
    {
        _agent.speed = moveSpeed;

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
            }
        }
    }
    public void DealDamage(float damageDealt)
    {

    }
    public void TakeDamage(float damageTaken)
    {

    }
}
