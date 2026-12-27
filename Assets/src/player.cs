using UnityEngine;

public class player : MonoBehaviour
{   

    [Header("HorizontalMovementProperties")]
    [SerializeField] private float playerSpeed = 8.3f;



    [Header("MainPlayerObject")]
    // Rigidbody2D is a component that allows a GameObject to be affected by 2D physics
    [SerializeField] private Rigidbody2D rbObject;




    [Header("virticalMovementProperties")]
    [SerializeField] public float jumpForce = 12f;
    [SerializeField] private float maxJumpTime = 0.25f; // Max time player can rise while holding
    [SerializeField] private float maxFallSpeed = 18f;  // Caps terminal velocity




    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;




    // horizontalInput is a variable that stores the horizontal input from the player
    private float horizontalInput;
    private float jumpTimeCounter;
    private bool isJumping;
    private bool isGounded;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rbObject = GetComponent<Rigidbody2D>(); //get the Rigidbody2D component attached to the GameObject this script is attached to
    }

    // Update is called once per frame
    //best for reading input for higher frame rate
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");          //read horizontal input from player


        //check if player is touching ground
        isGounded = Physics2D.Raycast (groundCheck.position, Vector2.down, groundCheckRadius, groundLayer);  


        //check if input is w/space and player is gounded
        //change state of player to isjumping and set timer to full
        if((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && isGounded)
        {
            isJumping = true;
            jumpTimeCounter = maxJumpTime;
        }


        //check if input is w/space holding and player is airborne
        //reduce timer and set isjumping false
        if((Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W)) && isJumping)
        {
            if(jumpTimeCounter > 0)
            {
                jumpTimeCounter -= Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        } 


        //if input is released stop jumping 
        if(Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.Space))
        {
            isJumping = false;
            if(rbObject.linearVelocity.y > 0)
            {
                                                    //rbObject.linearVelocity.y = gives the currnet velocity of the object
                rbObject.linearVelocity = new Vector2(rbObject.linearVelocity.x, 0f); //keef the x axis/ horizontal velocity same and set y / vertical velocity = 0f
            }
        }
        
    }

    // FixedUpdate is called at a fixed interval and is best for handling physics
    void FixedUpdate()
    {
        //liner velocity across y-axis
        float rbObjecgtLinerVelocityY = rbObject.linearVelocity.y;

        if (isJumping)
        {
            rbObjecgtLinerVelocityY = jumpForce;
        }
        else if (rbObjecgtLinerVelocityY < -maxFallSpeed)
        {
            // Prevent falling too fast
            rbObjecgtLinerVelocityY = -maxFallSpeed;
        }


        rbObject.linearVelocity = new Vector2(horizontalInput * playerSpeed, rbObjecgtLinerVelocityY);
        
    }
}
