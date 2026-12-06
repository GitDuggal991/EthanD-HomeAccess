using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMove : MonoBehaviour
{
    //Enemy will rush at the player at fast speeds. 
    //Due to this, it can easily get stuck on obstacles and it can be easy to maneuver away from.
    //However, it always knows where you are.

    public Transform player;
    private NavMeshAgent agent;

    public float speed;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;
    }

    void Update()
    {
        if (player != null)
        {
            agent.SetDestination(player.position);
        }
    }
}
