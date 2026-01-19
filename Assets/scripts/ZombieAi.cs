using UnityEngine;
using UnityEngine.AI;

public class ZombieAi : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;
    public Animator animator;

    public float walkSpeed = 3.0f;
    public float runSpeed = 6.0f;
    public float runDistance = 15.0f;
    public float attackDistance = 2.0f;
    public int damage = 10;
    public float timeBetweenAttacks = 1.5f;
    private float attackTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        // --- SAFETY FIX 1: Destroy if fallen through floor ---
        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
            return;
        }

        if (player == null) return;

        // --- SAFETY FIX 2: Stop Crash if Agent isn't ready ---
        if (agent == null || !agent.isOnNavMesh || !agent.isActiveAndEnabled) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // Movement Logic
        if (distance <= runDistance && distance > attackDistance)
        {
            agent.speed = runSpeed;
            animator.SetBool("isRunning", true);
        }
        else
        {
            agent.speed = walkSpeed;
            animator.SetBool("isRunning", false);
        }

        // Attack Logic
        if (distance <= attackDistance)
        {
            agent.isStopped = true;
            animator.SetBool("isRunning", false);

            if (Time.time >= attackTimer)
            {
                Attack();
                attackTimer = Time.time + timeBetweenAttacks;
            }
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
    }

    void Attack()
    {
        PlayerHealth ph = player.GetComponent<PlayerHealth>();
        if (ph != null) ph.TakeDamage(damage);
    }
}