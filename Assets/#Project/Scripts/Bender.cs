using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


// Ceci est mon script original pour l'exercice de base donné par Bastien le 23/09/2025
[RequireComponent(typeof(NavMeshAgent))]

public class Bender : MonoBehaviour
{

    [SerializeField] List<Transform> wayPoints;
    private Transform theWayPoint;

    NavMeshAgent agent;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        Transform theWayPoint = randomWayPoint();
        agent.SetDestination(theWayPoint.position); // Ici, on n'a pas besoin de préciser transform avant, puisqu'on l'a fait lors de la déclaration de la variable plus haut.
    }

    void Update()
    {

    }

    private Transform randomWayPoint()
    {
        int wayPointChoice = Random.Range(0, wayPoints.Count);
        return wayPoints[wayPointChoice];
    }


}
