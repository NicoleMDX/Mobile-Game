using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
	[SerializeField] private Transform player;
	[SerializeField] private Transform RespawnPoint;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			player.transform.position = RespawnPoint.transform.position;
			Physics.SyncTransforms();
		}
	}
}
