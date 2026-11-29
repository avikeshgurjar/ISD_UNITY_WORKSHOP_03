using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 
public class CatchDetector : MonoBehaviour
{
    public TMP_Text scoreText; 
    private int score = 0;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            score += 10;
            scoreText.text = "Score: " + score;
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("Bomb"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
