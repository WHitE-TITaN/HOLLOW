using System.Numerics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UserInput : MonoBehaviour
{
    //making UserInput as a singleton so that it can be accessed from anywhere in the project
    //and have only one copy
    public static UserInput instance;


    //controles refrence
    [HideInInspector] public Controles controles;
    [HideInInspector] public UnityEngine.Vector2 moveInput;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        controles = new Controles();
        controles.Movement.move.performed += ctx => moveInput = ctx.ReadValue<UnityEngine.Vector2>();
    }

    private void OnEnable()
    {
        controles.Enable();
    }

    private void OnDisable()
    {
        controles.Disable();
    }
    
}
