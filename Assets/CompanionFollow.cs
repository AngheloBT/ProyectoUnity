using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class CompanionFollow : MonoBehaviour
{
    public Transform player;
    public float followDistance = 1.8f;
    public float runDistance = 5f;

    private NavMeshAgent agent;
    private Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        if (player == null)
        {
            GameObject found = GameObject.FindWithTag("Player");
            if (found) player = found.transform;
        }

        agent.stoppingDistance = followDistance;
        agent.speed = 2f; // velocidad base
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > followDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
            agent.speed = distance > runDistance ? 5f : 2f;
        }
        else
        {
            agent.isStopped = true;
        }

        // Animación según velocidad del agente
        float speedPercent = agent.velocity.magnitude / agent.speed;
        animator.SetFloat("Speed", speedPercent);
    }
}
