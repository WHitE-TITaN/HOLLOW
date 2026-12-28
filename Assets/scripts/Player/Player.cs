using Mono.Cecil;
using NUnit.Framework;
using Unity.AppUI.Redux.DevTools;
using Unity.InferenceEngine;
using Unity.VisualScripting;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{   
    [Header("ALL OBJECTS")]
    [SerializeField] public Rigidbody2D rb;
    [SerializeField] public Transform rightSide, leftSide;
    [HideInInspector] private Collider2D collision;
    [SerializeField] private PhysicsMaterial2D airMaterial;


    [Header("Movement")]
    //movement speed 
    [SerializeField] private float moveSpeed = 7.5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float jumpTime = 0.35f;
    

    [Header("Ground Check")]
    [SerializeField] private LayerMask WhatIsGround;
    [SerializeField] private float extraHight = 0.25f;

    //catching input and calculation 
    private float moveInput;
    private RaycastHit2D GroundHit;
    private bool isJumping;
    private bool isFalling;
    private float jumpTimeCounter;

    [Header("Direction")]
    [SerializeField] public bool isFacingRight = true;

    #region  Main
    private void Start()
    {
        //select the PLAYER as rigidBody
        rb = GetComponent<Rigidbody2D>();
        //get the box collider of the player
        collision = GetComponent<Collider2D>();
        //get the layer mask for ground
        WhatIsGround = LayerMask.GetMask("Ground");
        //get left and right and Head
        rightSide = transform.Find("right");
        leftSide = transform.Find("left");
        //physics metarial for air on jump {no Friction}
        airMaterial = Resources.Load<PhysicsMaterial2D>(
            "Materials/NoFrictionOnJump"
        );
        
        //load Directions
        STartigDirectionCheck();
    }

    private void Update()
    {
        Move();
        Jump();
        //if(!isJumping) collision.sharedMaterial = null;
    }
    #endregion


    #region Movement
    private void Move()
    {
        //read movement fromuser input
        moveInput = UserInput.instance.moveInput.x;
        //if pressing left or right rotate the character
        if(moveInput > 0 || moveInput < 0)
        {
            TurnCheck();
        }
        //apply velocity to the player
        rb.linearVelocity = new Vector2(moveInput * 7.5f, rb.linearVelocity.y);
    }
    #endregion


    #region Jump
    private void Jump()
    {
        //button was pressed and start jump
        if (UserInput.instance.controles.Jumping.Jump.WasPressedThisFrame() && IsGrounded())
        {
            isJumping = true;
            jumpTimeCounter = jumpTime;
            collision.sharedMaterial = airMaterial;  //apply air - friction = 0 so it dont stuck to the walls
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (UserInput.instance.controles.Jumping.Jump.IsPressed())
        {
            if(jumpTimeCounter > 0 && isJumping)
            {
                collision.sharedMaterial = airMaterial;  //apply air - friction = 0 so it dont stuck to the walls
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpTimeCounter -= Time.deltaTime;
            }
            else
            {
                isJumping = false;
                rb.sharedMaterial = null; //{remove air - friction = 0}
            }
        }

        if (UserInput.instance.controles.Jumping.Jump.WasReleasedThisFrame())
        {
            isJumping = false;
            rb.sharedMaterial = null; //{remove air - friction = 0}
        }
    }
    #endregion


    #region  Directions
    //checking where the model is facing
    private void STartigDirectionCheck()
    {
        //compair empty tranform position.
        isFacingRight = 
            rightSide.transform.position.x > 
            leftSide.transform.position.x ? 
            true : false;
    }

    private void TurnCheck()
    {
        if(UserInput.instance.moveInput.x > 0 && !isFacingRight)
        {
            //turn right
            Turn();
        }

        if(UserInput.instance.moveInput.x < 0 && isFacingRight)
        {
            //turn left
            Turn();
        }
    }

    private void Turn()
    {
        if (isFacingRight)
        {
            //rotate the image around the y axis 180 degrees
            Vector3 rotate = new Vector3(transform.rotation.x, 180f,transform.rotation.z);
            transform.rotation = Quaternion.Euler(rotate);
            isFacingRight = !isFacingRight;
        }
        else
        {
            Vector3 rotate = new Vector3(transform.rotation.x, 0f,transform.rotation.z);
            transform.rotation = Quaternion.Euler(rotate);
            isFacingRight = !isFacingRight;
        }
    }
    #endregion


    #region  Ground Check
    private bool IsGrounded()
    {
        GroundHit = Physics2D.BoxCast(collision.bounds.center, 
                                    collision.bounds.size, 
                                    0f,
                                    Vector2.down, 
                                    extraHight,
                                    WhatIsGround);
        if(GroundHit.collider != null)
        {
            return true;
        }
        return false;
    }
    #endregion 
}