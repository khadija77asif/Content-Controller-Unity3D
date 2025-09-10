using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Animation : MonoBehaviour
{
    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    public float turnSpeed = 100f; // Rotation speed in degrees/sec

    private Animator animator;
    private Rigidbody rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        rb.freezeRotation = true; // Prevent Rigidbody from tipping over
    }

    void Update()
    {
        // Get input
        bool forwardPress = Input.GetKey("w");
        bool shift = Input.GetKey("left shift");
        bool turnRight = Input.GetKey("d");
        bool turnLeft = Input.GetKey("a");

        // Handle forward/backward animations
        animator.SetBool("isWalking", forwardPress && !shift);
        animator.SetBool("isRunning", forwardPress && shift);

        // Handle turning animations
        animator.SetBool("turnRight", turnRight);
        animator.SetBool("turnLeft", turnLeft);
    }

    void FixedUpdate()
    {
        // Forward movement
        Vector3 movement = Vector3.zero;

        if (Input.GetKey("w"))
        {
            movement = transform.forward * (Input.GetKey("left shift") ? runSpeed : walkSpeed) * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + movement);
        }

        // Turning movement (rotation)
        float turn = 0f;
        if (Input.GetKey("d")) turn = 1f;
        if (Input.GetKey("a")) turn = -1f;

        if (turn != 0f)
        {
            Quaternion rotation = Quaternion.Euler(0f, turn * turnSpeed * Time.fixedDeltaTime, 0f);
            rb.MoveRotation(rb.rotation * rotation);
        }
    }
}
