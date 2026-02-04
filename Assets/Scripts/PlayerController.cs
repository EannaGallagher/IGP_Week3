using UnityEngine;
using UnityEngine.InputSystem;

//handle input from the player
//move the game object
public class PlayerController : MonoBehaviour
{
    public Vector2 movementInput;
    public float movementSpeed = 100;
    private Rigidbody2D body;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
       body.linearVelocity = movementInput * movementSpeed * Time.deltaTime; 
    }

    void OnMove(InputValue inputValue)
    {
        movementInput = inputValue.Get<Vector2>();
    }
}
