using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Rigidbody theRB;
    public float moveSpeed = 5f, jumpForce = 5f;

    private Vector2 moveInput;
    public Animator anim;

    //OK THIS IS A REFERENCE TO PLAYER RATHER THAN SPRITE
    public Animator flipAnim;

    public SpriteRenderer theSR;

    private bool movingBackwards;
    private bool facingLeft = false; // assume you start right

    private float lastX;
    private float lastY;


    public Transform groundPoint;
    public LayerMask whatIsGround;

    private bool isGrounded;
    public bool canMove = true; // New variable to control movement

    void Update()
    {
        if (!canMove)
        {
            // Stop all movement and return if dialogue is active
            theRB.linearVelocity = Vector3.zero;
            // if (anim != null) anim.SetFloat("moveSpeed", 0);
            return;
        }

        // Movement input
        moveInput.x = Input.GetAxis("Horizontal");
        moveInput.y = Input.GetAxis("Vertical");
        moveInput.Normalize();

         // clamp tiny Y movement to avoid back/forward flicker
        if (Mathf.Abs(moveInput.y) < 0.2f)
        {
            moveInput.y = 0f;
        }

        //  // Optionally: snap to 4 main directions instead of diagonals
        // // Uncomment below if desired
        
        // if (moveInput.magnitude > 0.1f)
        // {
        //     if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
        //     {
        //         moveInput.y = 0f;
        //         moveInput.x = Mathf.Sign(moveInput.x);
        //     }
        //     else
        //     {
        //         moveInput.x = 0f;
        //         moveInput.y = Mathf.Sign(moveInput.y);
        //     }
        // }
        

        // Direction tracking
        // Direction tracking (handles clean facing when moving left/right)
        if (moveInput != Vector2.zero)
        {
            if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
            {
                // Moving mostly left/right → force facing forward
                lastX = moveInput.x;
                lastY = -1f; // 👈 ensures it uses forward-facing version
            }
            else
            {
                // Mostly vertical → keep actual up/down
                lastX = moveInput.x;
                lastY = moveInput.y;
            }

            anim.SetFloat("lastX", lastX);
            anim.SetFloat("lastY", lastY);
        }




         // Trigger Flip when changing horizontal direction
        if (moveInput.x > 0 && facingLeft)
        {
            flipAnim.SetTrigger("FlipRight");
            facingLeft = false;
        }
        else if (moveInput.x < 0 && !facingLeft)
        {
            flipAnim.SetTrigger("FlipLeft");
            facingLeft = true;
        }

        // Apply velocity for movement
        theRB.linearVelocity = new Vector3(-moveInput.x * moveSpeed, theRB.linearVelocity.y, -moveInput.y * moveSpeed);

         // 🎮 ANIMATOR UPDATE
        bool isActuallyMoving = moveInput.magnitude > 0.1f;
        anim.SetBool("isMoving", isActuallyMoving);

        // // Update Animator parameters
        // if (anim != null)
        // {
        //     anim.SetFloat("moveX", moveInput.x);
        //     anim.SetFloat("moveY", moveInput.y);
        //     anim.SetFloat("lastX", lastX);
        //     anim.SetFloat("lastY", lastY);
        //     bool isActuallyMoving = moveInput.magnitude > 0.1f;
        //     anim.SetBool("isMoving", isActuallyMoving);

        // }

        if (isActuallyMoving)
{
    anim.SetFloat("moveX", moveInput.x);
    anim.SetFloat("moveY", moveInput.y);
    // Don't update lastX/lastY again here — we already did that above!
}


        // Raycast for ground detection
        RaycastHit hit;
        if (Physics.Raycast(groundPoint.position, Vector3.down, out hit, 2f, whatIsGround))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }

        Debug.DrawRay(groundPoint.position, Vector3.down * 2f, Color.red);

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            theRB.linearVelocity = new Vector3(theRB.linearVelocity.x, jumpForce, theRB.linearVelocity.z);
            SoundManager.instance.PlayJump();
        }

        // Update Animator grounded status
        if (anim != null)
        {
            anim.SetBool("onGround", isGrounded);
        }

        // //DOES FLIPPING MAYBE GET RID OF
        // if (!theSR.flipX && moveInput.x < 0)
        // {
        //     // theSR.flipX = true;

        //     flipAnim.SetTrigger("Flip");
        // }
        // else if (theSR.flipX && moveInput.x > 0)
        // {
        //     // theSR.flipX = false;
        // }

        if(!movingBackwards && moveInput.y > 0)
        {
            movingBackwards = true;
            flipAnim.SetTrigger("Flip");
        }
        else if(movingBackwards && moveInput.y < 0)
        {
            movingBackwards = false;
        }
        // anim.SetBool("movingBackwards", movingBackwards);

    }
}
