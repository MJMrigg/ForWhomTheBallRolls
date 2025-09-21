using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SocialPlatforms.Impl;

public class EnemyMovement : MonoBehaviour
{
    public Transform target; //Target the enemy will chase
    private NavMeshAgent navMeshAgent; //Agent the enemy will use to chase the player

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Get NavMeshAgent
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if(target != null) //If there is a target
        {
            //Chase them
            navMeshAgent.SetDestination(target.position);
        }
    }
}
