using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float screenBoundary = 7.5f;

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        Vector3 newPosition = transform.position + Vector3.right * moveInput * moveSpeed * Time.deltaTime;
        
        newPosition.x = Mathf.Clamp(newPosition.x, -screenBoundary, screenBoundary);
        transform.position = newPosition;
    }
}


