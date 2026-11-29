using UnityEngine;

public class CleanUp : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball") || other.CompareTag("Bomb"))
        {
            Destroy(other.gameObject);
        }
    }
}

