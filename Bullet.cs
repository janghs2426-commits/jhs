using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speedMax = 10f;
    public float speedMin = 4f;
    private Rigidbody bulletRigidbody;
    private float speed;

    void Start()
    {
        speed = Random.Range(speedMin, speedMax);
        bulletRigidbody = GetComponent<Rigidbody>();
        bulletRigidbody.linearVelocity = transform.forward * speed;
        Destroy(gameObject, 10f);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" || other.tag == "Cube" || other.tag == "Wall") { 
            PlayerController playerController = other.GetComponent<PlayerController>();

            if (playerController != null)
            {
                playerController.Die();
            }
            Destroy(gameObject);
        }
    }
}
