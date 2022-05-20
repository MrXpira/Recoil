using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BasicEnemy : MonoBehaviour
{
    GameManager gm;
    SpawnManager sm;
    public int health;
    public FirstPersonController fpc;
    public NavMeshAgent agent;
    public Transform playerPos;
    private Vector3 playerPosOld;
    public GameObject projectile;
    public LayerMask whatIsGround, whatIsPlayer;

    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;

    public float attackDelay;
    bool alreadyAttacked;


    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;

    void Start()
    {
        playerPos = GameObject.Find("FirstPersonController").transform;
        playerPosOld = playerPos.position;
        agent = GetComponent<NavMeshAgent>();
        fpc = GameObject.Find("FirstPersonController").GetComponent<FirstPersonController>();
        gm = GameObject.Find("GameManager").GetComponent<GameManager>();
        sm = GameObject.Find("Spawn Manager").GetComponent<SpawnManager>();
    }

    void Update()
    {
        if (gm.isRunning())
        {
            playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
            playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);
            playerPos = GameObject.Find("FirstPersonController").transform;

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

            playerPosOld = playerPos.position;
        }
        else
        {
            agent.SetDestination(transform.position);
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
        Vector3 playerVector = new Vector3(playerPos.position.x, transform.position.y, playerPos.position.z);
        Vector3 targetVector = playerVector - transform.position;
        Quaternion rotation = Quaternion.LookRotation(targetVector, Vector3.up);
        transform.rotation = rotation;

        if (!alreadyAttacked)
        {
            if (fpc.IsGrounded)
            {
                Vector3 direction = playerPos.position - transform.position;
                direction.y -= 1;
                Vector3 dn = direction.normalized;
                Rigidbody projRb = Instantiate(projectile, transform.position + (Vector3.up * 1.5f), Quaternion.identity).GetComponent<Rigidbody>();
                projRb.AddForce(dn * 32f, ForceMode.Impulse);
                alreadyAttacked = true;
                Invoke(nameof(ResetAttack), attackDelay);
            }
            else
            {
                Vector3 direction = playerPos.position - transform.position;
                Vector3 playerSpeed = (playerPosOld - playerPos.position) / Time.deltaTime;
                direction.y -= 1;
                Vector3 dn = (direction + playerSpeed).normalized;
                Rigidbody projRb = Instantiate(projectile, transform.position + (Vector3.up * 1.5f), Quaternion.identity).GetComponent<Rigidbody>();
                projRb.AddForce(dn * 32f, ForceMode.Impulse);
                alreadyAttacked = true;
                Invoke(nameof(ResetAttack), attackDelay);
            }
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
            sm.enemiesDefeated++;
            Invoke(nameof(DestroyEnemy), 0f);
        }
    }
    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }
}
