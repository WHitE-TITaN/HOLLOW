using Unity.AppUI.Redux.DevTools;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{   
    [Header("ALL OBJECTS")]
    [SerializeField]public Rigidbody2D rb;
    [SerializeField] public Transform rightSide, leftSide;

    [Header("Movement")]
    //movement speed 
    [SerializeField] private float moveSpeed = 7.5f;
    //catching input 
    private float moveInput;

    [Header("Direction")]
    [SerializeField] public bool isFacingRight = true;


    private void Start()
    {
        //select the PLAYER as rigidBody
        rb = GetComponent<Rigidbody2D>();
        //load Directions
        STartigDirectionCheck();
    }

    private void Update()
    {
        Move();
    }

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

}