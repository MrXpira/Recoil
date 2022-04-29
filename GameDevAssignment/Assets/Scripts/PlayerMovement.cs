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
    Vector3 move;
    public bool _isGrounded;

    void Update()
    {
        calculateGravity();
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        
        float yVelocity = velocity.y;
        if (_isGrounded)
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
            //moveCharacter(move * 4f);
        }
        velocity.y = yVelocity;
        Debug.Log(velocity);

        

        checkGround();
        checkJump();
        moveCharacter(velocity);

    }
    public void moveCharacter (Vector3 velocity)
    {
        controller.Move(velocity * Time.deltaTime);
    }
    public void calculateVelocity(Vector3 velocity, bool Impulse)
    {
        StartCoroutine(Force(velocity));
    }
    IEnumerator Force(Vector3 force)
    {
        float totalForceAdded = 0;
        velocity.y += force.y;
        while (totalForceAdded <= force.magnitude) // Get velocity here and stop when it gets to that velocity
        {
            moveCharacter(force);
            //Debug.Log(totalForceAdded);
            totalForceAdded += force.magnitude * Time.deltaTime;
            


            yield return null;
        }
       
    }
    private bool checkGround()
    {
        Debug.DrawRay(transform.position, Vector3.down);
        if (Physics.Raycast(transform.position, Vector3.down,  controller.height / 2 + .4f)) 
        {
            _isGrounded = true;
            velocity.y = 0f;
        } else
        {
            _isGrounded = false;
        }
        return _isGrounded;
    }
    private void checkJump()
    {
        if (Input.GetButtonDown("Jump") && _isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            
        }
    }
    private void calculateGravity()
    {
        velocity.y += gravity * Time.deltaTime; 
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, velocity * 50);
        Gizmos.DrawLine(transform.position, transform.position * (controller.height / 2));
        
    }
}
