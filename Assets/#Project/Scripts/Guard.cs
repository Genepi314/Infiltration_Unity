using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Guard : MonoBehaviour
{
    public enum GuardState
    {
        Patrol,
        Chase,
    }

    private GuardState state;
    [SerializeField] Transform wayPoints;
    NavMeshAgent agent;

    [Header("Vision")]
    [SerializeField] float maxDistance;
    [SerializeField] float maxAngle;
    [SerializeField] Transform playerTransform;
    [SerializeField] AudioSource audioSource;

    void ChooseNewDestination()
    {
        // Pour une patrouille au hasard :
        int index = Random.Range(0, wayPoints.childCount);
        Transform dest = wayPoints.GetChild(index); // dest pour destination.
        agent.SetDestination(dest.position);
    }
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        state = GuardState.Patrol;
        ChooseNewDestination();
    }

    void Update()
    {
        // if (Vector3.Distance(agent.destination, transform.position) <= 0.5f)

        switch (state)
        {
            case GuardState.Patrol:
                if (agent.remainingDistance <= 0.5f)
                {
                    ChooseNewDestination();
                }
                if (CanWeSeeThePlayer())
                {
                    audioSource.Play();
                    state = GuardState.Chase;
                }
                break;
            case GuardState.Chase:
                agent.SetDestination(playerTransform.position);
                if (!CanWeSeeThePlayer())
                {
                    state = GuardState.Patrol;
                }
                break;
        }


        bool CanWeSeeThePlayer()
        {
            RaycastHit hit;
            Vector3 playerDirection = playerTransform.position - transform.position;
            if (Physics.Raycast(transform.position + Vector3.up * 0.3f, playerDirection, out hit, maxDistance)) // hit est une "argument de sortie". Unity va remplir la variable "hit" avec une partie des résultats de la fonction.
            {
                if (hit.collider.CompareTag("Player"))
                {
                    if (Vector3.Angle(transform.forward, playerDirection) <= maxAngle)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
