using UnityEngine;

public class ProjectileApple : MonoBehaviour
{
    public float speed = 15f;
    public float lifeTime = 3f; // Destroys the apple after 3 seconds so it doesn't linger forever

    private void Start()
    {
        // Destroy the apple after a set time to clean up memory
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        // Move straight forward constantly without gravity
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}
