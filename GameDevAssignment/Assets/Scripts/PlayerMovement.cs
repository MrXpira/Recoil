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
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    public float jumpHeight = 5f;

    Vector3 velocity;
    Vector3 gravityVelocity;
    Vector3 move;
    public bool isGrounded;

    void Update()
    {        
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        
        if (isGrounded)
        {
            move = transform.right * x + transform.forward * z;
            if (Input.GetKey(KeyCode.LeftControl))
            {
                velocity = move * sprintSpeed;
            } else {
                velocity = move * walkSpeed;
            }
            
        }
        else
        {
            move = transform.right * x + transform.forward * z;
            calculateVelocity(move * 4f);
        }
        //Debug.Log(controller.velocity);

        calculateVelocity(velocity);

        checkGround();
        checkJump();
        calculateGravity();
    }
    public void calculateVelocity (Vector3 velocity)
    {
        controller.Move(velocity * Time.deltaTime);
        
    }
    public void calculateVelocity(Vector3 velocity, bool Impulse)
    {
        StartCoroutine(Force(velocity));
    }
    IEnumerator Force(Vector3 velocity)
    {
        
        while (!isGrounded) // Get velocity here and stop when it gets to that velocity
        {
            controller.Move(velocity * Time.deltaTime);
            yield return null;
        }
        
        /*
        controller.Move(velocity * Time.deltaTime);
        yield return null;
        */
    }
    private bool checkGround()
    {
        Debug.DrawRay(transform.position, Vector3.down);
        if (Physics.Raycast(transform.position, Vector3.down,  controller.height / 2 + .1f)) //  && velocity.y < 0
        {
            isGrounded = true;
            gravityVelocity.y = -2f;
        } else
        {
            isGrounded = false;
        }
        return isGrounded;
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
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, velocity * 50);
        Gizmos.DrawLine(transform.position, transform.position * (controller.height / 2));
        
    }
}
