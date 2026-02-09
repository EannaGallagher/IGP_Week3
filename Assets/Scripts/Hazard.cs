using UnityEngine;

public class Hazard : MonoBehaviour
{
    public int DamageAmount = 50;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerRespawn respawn = collision.gameObject.GetComponent<PlayerRespawn>();
            ObjectHealth playerHealth = collision.GetComponent<ObjectHealth>();

            if (respawn != null && playerHealth != null)
            {
                playerHealth.ApplyDamage(DamageAmount);

                if (playerHealth.GetHealth() <= 0)
                {
                    respawn.RespawnToStart();
                    playerHealth.ResetHealth();
                }
            }
        }
    }
}
