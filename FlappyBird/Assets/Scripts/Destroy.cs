using UnityEngine;

public class Destroy : MonoBehaviour
{
	private float timetoDestroy = 5.0f;

	private void Start()
	{
		Object.Destroy(gameObject, timetoDestroy);
	}
}