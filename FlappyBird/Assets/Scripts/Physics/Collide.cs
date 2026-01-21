using UnityEngine;

public class Collide : MonoBehaviour
{
	void OnCollisionEnter2D(UnityEngine.Collision2D collision)
	{
		Debug.Log("Collided");
		Destroy(collision.gameObject);
	}
}