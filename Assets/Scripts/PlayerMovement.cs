using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour

{
    float speed = 8f;
    float jumpforce = 10f;
    private Rigidbody rb;
    Vector2 move;
    Animator a;

    private void Awake()
    {
        // Cache the Rigidbody component so we don't call GetComponent repeatedly
        rb = GetComponent<Rigidbody>();
        a = transform.GetComponent<Animator>();
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        move = context.ReadValue<Vector2>();

    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Jump");
            rb.AddForce(Vector3.up * jumpforce, ForceMode.Impulse);
        }
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Crouch");
            transform.localScale = new Vector3(1, 0.5f, 1);
        }
        if (context.canceled)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    public void OnAttackLight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Normal Attack");
        }
    }


    private void Update()
    {
        Vector3 moveDir = new Vector3(move.x, 0f, 0f);

        Vector3 targetVelocity = moveDir * speed;

        // Preserve the current vertical velocity (so gravity and jumping still work)
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
        if (move.magnitude > 0)
        {
            a.SetBool("IsWalking", true);
        }
        else if (move.magnitude == 0)
        {
            {
                a.SetBool("IsWalking", false);

            }
            Debug.Log(move.magnitude);
        }


    }
}
