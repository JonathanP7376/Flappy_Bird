using UnityEngine;

public class Spawner : MonoBehaviour
{
	public GameObject myPrefab;

	private void Start()
	{
		if (myPrefab != null)
		{
			GameObject spawnedObject= Instantiate(myPrefab);
		}
	}
}