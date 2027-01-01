using Mono.Cecil;
using NUnit.Framework;
using TMPro;
using Unity.AppUI.Redux.DevTools;
using Unity.InferenceEngine;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor.Build;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Analytics;
using UnityEngine.Rendering;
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
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private float coyote_time = 0.3f;
    [SerializeField] private float jumpTime = 0.35f;
    [SerializeField] private bool offEdgeJump, canUseOffSet;
    [SerializeField] private float maxBufferTime = 1f;
    

    [Header("Ground Check")]
    [SerializeField] private LayerMask WhatIsGround;
    [HideInInspector] public bool isGrounded;
    [SerializeField] private float extraHight = 0.25f;
    



    //catching input and calculation 
    private float moveInput;
    private RaycastHit2D GroundHit;
    private bool isJumping;
    private float coyoteCounter;
    private bool isFalling;
    private float jumpTimeCounter;
    private float defaultGravityScale;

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
        
        //get the default gravity for transition
        defaultGravityScale = rb.gravityScale;
        collision.sharedMaterial = airMaterial;  //apply air - friction = 0 so it dont stuck to the walls

        //load Directions
        STartigDirectionCheck();
        //perform a falling check and check for ground
        IsGrounded();
    }


    private void Update()
    {
        isGrounded = IsGrounded();
        Move();
        Jump();
    }


    private void FixedUpdate()
    {
        //check if the player is grounded and apply coyote time 
        if (isGrounded)
        {
            coyoteCounter = coyote_time;
            canUseOffSet = true;
            isFalling = false;
        }
        else
        {
            coyoteCounter = Mathf.Max(0f, coyoteCounter - Time.deltaTime);
            isFalling = rb.linearVelocity.y < 0f;
        }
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
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
    #endregion



    #region Jump
    private void Jump()
    {
        float jumpBuffer_timer = 0f;
        
        #region Jump Buffer=
        if (UserInput.instance.controles.Jumping.Jump.WasPressedThisFrame())
        {
            jumpBuffer_timer = maxBufferTime;
        }
        else
        {
            jumpBuffer_timer = Mathf.Max(0f, jumpBuffer_timer - Time.deltaTime);
        }

        //
        if(coyoteCounter > 0f && canUseOffSet && isGrounded && jumpBuffer_timer > 0)
        {
            canUseOffSet = false;
            isFalling = false;
            coyoteCounter = 0f;
            isJumping = true;
            jumpTimeCounter = jumpTime;   
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        #endregion



        if (UserInput.instance.controles.Jumping.Jump.IsPressed())
        {
            if(jumpTimeCounter > 0 && isJumping)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpTimeCounter -= Time.deltaTime;
            }
            else
            {
                isJumping = false;
                //collision.sharedMaterial = null; //{remove air - friction = 0}
                isFalling = true;
            }
        }



        if (UserInput.instance.controles.Jumping.Jump.WasReleasedThisFrame())
        {
            isJumping = false;
            //rb.sharedMaterial = null; //{remove air - friction = 0}
            isFalling = true;
            if (rb.linearVelocity.y > 0 ) 
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }

        //if player is falling increasing the velocity
        rb.gravityScale =  rb.linearVelocityY < 0 ?
                                defaultGravityScale * 1.5f : 
                                defaultGravityScale;
        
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
        return GroundHit.collider != null;
       
    }
    #endregion 
}