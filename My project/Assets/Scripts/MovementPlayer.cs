using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody rb;
    [SerializeField] private float speed = 5f;
    private Vector2 rotation;
    private Boolean isHitMusicBox = false;
    private MusicBoxScripts interactMusicBox = null;
    private StateManager stateManager;

    void Start()
    {
        stateManager = FindFirstObjectByType<StateManager>();
        rb = this.GetComponent<Rigidbody>();
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        rotation = context.ReadValue<Vector2>();
    }

    public void MovementPlayerInput(int playerNumber)
    {
        float newForce = 350f * 5f;
        Vector3 rotationVector = new Vector3(rotation.x, 0, rotation.y);

        rb.AddForce(rotationVector * newForce * Time.deltaTime);
        Console.WriteLine("Control 2 = "+Input.GetAxis("Vertical"));
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.started && isHitMusicBox && interactMusicBox != null)
        {
            interactMusicBox.Playing();
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("MusicBox"))
        {
            Debug.Log("Player collided with MusicBox");
            isHitMusicBox = true;
            interactMusicBox = collision.gameObject.GetComponent<MusicBoxScripts>();
        }
    }

    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("MusicBox"))
        {
            Debug.Log("Player exited collision with MusicBox");
            isHitMusicBox = false;
            interactMusicBox = null;
        }
    }

    public void ChangeState()
    {
        if(stateManager.GetCurrentState() == EnumState.moving)
        {
            stateManager.SetState(EnumState.ui);
        }
        else
        {
            stateManager.SetState(EnumState.moving);
        }
    }

    // Update is called once per frame
    void Update()
    {
        MovementPlayerInput(1);
        if(stateManager!=null && stateManager.GetCurrentState() == EnumState.moving)
        {
            Debug.Log("Player is moving");
        }
    }
}
