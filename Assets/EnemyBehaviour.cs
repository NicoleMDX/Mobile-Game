using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    public Transform player;
    private UnityEngine.AI.NavMeshAgent agent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (player != null)
        {
            agent.SetDestination(player.position);   //Moves AI to our position
        }
    }
}
