using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;

    public float walkSpeed = 8;
    public float sprintSpeed = 9;
    public float gravity = -9.81f;
    private Gizmos g; 
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    public float jumpHeight = 5f;

    Vector3 velocity;
    Vector3 gravityVelocity;
    Vector3 move;
    public bool isGrounded;
    // Update is called once per frame
    void Update()
    {
        Debug.Log(move);
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        
        if (isGrounded)
        {
            if (Input.GetKey(KeyCode.LeftControl))
            {
                velocity = move * sprintSpeed * Time.deltaTime;
            } else {
                velocity = move * walkSpeed * Time.deltaTime;
            }
            move = transform.right * x + transform.forward * z;
        }
        else
        {
            move = transform.right * x + transform.forward * z;
            calculateVelocity(move * 4f * Time.deltaTime);
        }
        

        calculateVelocity(velocity);

        checkGround();
        checkJump();
        calculateGravity();
    }
    public void calculateVelocity (Vector3 velocity)
    {
        controller.Move(velocity);
    }
    private void checkGround()
    {
        if (isGrounded && velocity.y < 0)
        {
            gravityVelocity.y = -2f;
        }
    }
    private void checkJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            gravityVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
    private void calculateGravity()
    {
        gravityVelocity.y += gravity * Time.deltaTime;
        controller.Move(gravityVelocity * Time.deltaTime);
    }
}
