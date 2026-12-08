using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody rb;
    [SerializeField] private float speed = 5f;
    private Vector2 rotation;

    void Start()
    {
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

    // Update is called once per frame
    void Update()
    {
        print("control = "+ Input.GetAxis("Vertical"));
        MovementPlayerInput(1);
    }
}
