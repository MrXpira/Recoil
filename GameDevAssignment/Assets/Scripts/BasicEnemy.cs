using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BasicEnemy : MonoBehaviour
{
    public int health;
    public PlayerMovement pm;
    public NavMeshAgent agent;
    public Transform playerPos;
    public GameObject projectile;
    public LayerMask whatIsGround, whatIsPlayer;

    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;

    public float attackDelay;
    bool alreadyAttacked;
    private Vector3 enemyToPlayer;
    private float turn;

    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;

    void Start()
    {
        playerPos = GameObject.Find("FirstPersonPlayer").transform;
        agent = GetComponent<NavMeshAgent>();
        pm = GameObject.Find("FirstPersonPlayer").GetComponent<PlayerMovement>();
    }

    void Update()
    {
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);
        playerPos = GameObject.Find("FirstPersonPlayer").transform;
        //Debug.Log(playerPos);

        if (!playerInSightRange && !playerInAttackRange)
        {
            Patroling();
        }
        else if (playerInSightRange && !playerInAttackRange)
        {
            ChasePlayer();
        }
        else if (playerInSightRange && playerInAttackRange)
        {
            Attack();
        }
    }

    private void Patroling()
    {
        agent.isStopped = false;
        if (!walkPointSet)
        {
            SearchWalkPoint();
        }
        if (walkPointSet)
        {
            agent.SetDestination(walkPoint);
        }
        Vector3 distanceToWalkPoint = transform.position - walkPoint;
        if (distanceToWalkPoint.magnitude < 1f)
        {
            walkPointSet = false;
        }
    }
    private void ChasePlayer()
    {
        agent.isStopped = false;
        agent.SetDestination(playerPos.position);
    }
    private void Attack()
    {
        agent.isStopped = true;

        Vector3 enemyPos = new Vector3(transform.position.x, playerPos.position.y, transform.position.z);
        Quaternion rotation = Quaternion.LookRotation(enemyPos, playerPos.position);
        Vector3 lookea = rotation.eulerAngles;
        Vector3 enemyea = transform.rotation.eulerAngles;
        Debug.Log(rotation.y);
        Quaternion quat = new Quaternion();
        quat.eulerAngles = new Vector3(enemyea.x, lookea.y, enemyea.z);
        transform.rotation = quat;
        //transform.rotation = new Quaternion(transform.rotation.x, rotation.y, transform.rotation.z, transform.rotation.w);
        //transform.rotation = rotation;

        /*
        enemyToPlayer = playerPos.position - transform.position;
        turn = Vector3.Angle(enemyToPlayer, transform.forward);
        Debug.Log(turn);
        if ((turn > 20.0f || turn < -20.0f) && Vector3.Distance(playerPos.position, transform.position) > 4 && pm.isGrounded)
        {
            transform.Rotate(Vector3.up, turn);
        }
        else if ((turn > 50.0f || turn < -50.0f) && Vector3.Distance(playerPos.position, transform.position) <= 4 && pm.isGrounded)
        {
            transform.Rotate(Vector3.up, turn);
        }
        */

        if (!alreadyAttacked)
        {
            Rigidbody projRb = Instantiate(projectile, transform.position + (Vector3.up * 1.5f), Quaternion.identity).GetComponent<Rigidbody>();
            projRb.AddForce(transform.forward * 32f, ForceMode.Impulse);
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), attackDelay);
        }
    }

    private void SearchWalkPoint()
    {
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);
        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);
        if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
        {
            walkPointSet = true;
        }
    }
    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Invoke(nameof(DestroyEnemy), 0.5f);
        }
    }
    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }
}
