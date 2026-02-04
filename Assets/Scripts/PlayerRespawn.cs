using Unity.VisualScripting;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector2 startPosition;
    private Rigidbody2D body;

    private void Start()
    {
        //get the rigid body from this game object
        body = GetComponent<Rigidbody2D>();

        //spawn position
        startPosition = body.position;
    }

    public void RespawnToStart()
    {
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0;

        body.position = startPosition;
    }
}
