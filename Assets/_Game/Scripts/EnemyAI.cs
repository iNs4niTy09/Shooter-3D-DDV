using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] Transform[] patrolPoints;
    [SerializeField] float detectionDistance = 14f;
    [SerializeField] float attackDistance = 9f;
    [SerializeField] float secondsBetweenAttacks = 1.2f;
    [SerializeField] int attackDamage = 8;
    [SerializeField] LayerMask sightMask = ~0;

    NavMeshAgent agent;
    Health myHealth;
    int patrolIndex;
    float nextAttack;
    bool registeredDeath;

    void Awake() { agent = GetComponent<NavMeshAgent>(); myHealth = GetComponent<Health>(); }

    void Start()
    {
        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found != null) player = found.transform;
        }
        if (agent.isOnNavMesh && patrolPoints.Length > 0) agent.SetDestination(patrolPoints[0].position);
    }

    void Update()
    {
        if (myHealth.IsDead)
        {
            if (!registeredDeath)
            {
                registeredDeath = true;
                if (agent.isOnNavMesh) agent.isStopped = true;
                GameManager.Instance?.EnemyDefeated();
                Destroy(gameObject, 1.2f);
            }
            return;
        }

        if (player == null || !agent.isOnNavMesh || (GameManager.Instance != null && GameManager.Instance.Finished)) return;
        Health playerHealth = player.GetComponent<Health>();
        if (playerHealth == null || playerHealth.IsDead) return;

        float distance = Vector3.Distance(transform.position, player.position);
        Vector3 eye = transform.position + Vector3.up * 1.3f;
        Vector3 target = player.position;
        bool canSee = false;

        if (distance <= detectionDistance)
        {
            Vector3 direction = (target - eye).normalized;
            RaycastHit[] hits = Physics.RaycastAll(eye, direction, detectionDistance,
                sightMask, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (RaycastHit hit in hits)
            {
                if (hit.collider.transform.IsChildOf(transform)) continue;
                canSee = hit.collider.GetComponentInParent<Health>() == playerHealth;
                break;
            }
        }

        if (canSee)
        {
            if (distance > attackDistance) { agent.isStopped = false; agent.SetDestination(player.position); }
            else
            {
                agent.isStopped = true;
                Vector3 look = player.position - transform.position; look.y = 0;
                if (look.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), Time.deltaTime * 5f);
                if (Time.time >= nextAttack) { playerHealth.TakeDamage(attackDamage); nextAttack = Time.time + secondsBetweenAttacks; }
            }
        }
        else if (patrolPoints.Length > 0)
        {
            agent.isStopped = false;
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.5f)
            {
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                agent.SetDestination(patrolPoints[patrolIndex].position);
            }
        }
        else agent.isStopped = true;
    }
}