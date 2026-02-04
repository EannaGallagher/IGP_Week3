using UnityEngine;

public class Exit : MonoBehaviour
{
    public int RequiredScore = 3;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ScoreManager scoreManager = collision.gameObject.GetComponent<ScoreManager>();

            if (scoreManager != null)
            {
                if (scoreManager.GetScore() >= RequiredScore)
                {
                    Application.Quit();
                    Debug.Log("Game Over");
                }
            }

        }
    }
}
