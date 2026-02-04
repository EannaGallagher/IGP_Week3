using UnityEngine;

public class Coin : MonoBehaviour
{
    public int Value = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            //collision.gameObject is the player
            //GetComponent is asking the player game object for its ScoreManager
            ScoreManager scoreManager = collision.gameObject.GetComponent<ScoreManager>();

            if (scoreManager != null)
            {
                scoreManager.Add(Value);

                //destroy gameobject, gameObject refers to the object the coin class is attached to
                //destroy.collision.gameObject, delete the player
                Destroy(gameObject);
            }

        }
    }
}
