using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int HealthAmount = 50;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ObjectHealth playerHealth = collision.GetComponent<ObjectHealth>();

            if (playerHealth != null && playerHealth.RequiresHealing() == true)
            {
                playerHealth.ApplyHealing(HealthAmount);
                Destroy(gameObject);
            }
        }
    }

}
