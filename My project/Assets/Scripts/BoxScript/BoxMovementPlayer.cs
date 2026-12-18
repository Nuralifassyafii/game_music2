using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class BoxMovementPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody rb;
    [SerializeField] private float speed = 1750f;
    [SerializeField] private int playerNumber;
    [SerializeField] private Transform resetPosition;

    private int playerScore = 0;
    private Vector2 rotation;
    private Boolean isHitMusicBox = false;
    private BoxScript interactBox = null;
    private StateManager stateManager;
    private WorldSystemManager worldSystemManager;

    void Start()
    {
        stateManager = FindFirstObjectByType<StateManager>();
        worldSystemManager = FindFirstObjectByType<WorldSystemManager>();
        rb = this.GetComponent<Rigidbody>();
    }

    public int GetPlayerNumber()
    {
        return playerNumber;
    }

    public int GetPlayerScore()
    {
        return playerScore;
    }

    public void AddScore(int score)
    {
        playerScore += score;
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        rotation = context.ReadValue<Vector2>();
    }

    public void MovementPlayerInput(int playerNumber)
    {
        Vector3 rotationVector = new Vector3(rotation.x, 0, rotation.y);

        rb.AddForce(rotationVector * speed * Time.deltaTime);
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        //add interact treasure box here
        if (context.started && isHitMusicBox && interactBox != null)
        {
            Debug.Log("Player " + playerNumber + " interacted with TreasureBox");
            interactBox.ShowCanvasQuiz(playerNumber);
        }
    }

    public void ResetPosition()
    {
        this.transform.position = resetPosition.position;
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("TreasureBox"))
        {
            Debug.Log("Player collided with TreasureBox");
            isHitMusicBox = true;
            //scan treasure box script
            interactBox = collision.gameObject.GetComponent<BoxScript>();
        }
    }

    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("TreasureBox"))
        {
            Debug.Log("Player exited collision with TreasureBox");
            isHitMusicBox = false;
            interactBox = null;
        }
    }

    public void ChangeState()
    {
        if (stateManager.GetCurrentState() == EnumState.moving)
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
        if (!worldSystemManager.GetIsMoving())
        {
            speed = 0f;
        }
        else
        {
            speed = 1750f;
        }
    }
}
