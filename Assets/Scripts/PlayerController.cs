using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Vector2 velocity = Vector2.zero;
    private Vector2 moveVector = Vector2.zero;
    private CharacterController2D characterController;

    public float moveSpeed = 1f;
    public float gravityValue = -9.81f;
    public float jumpHeight = 5f;
    public float playerHeight = 2f;
    public float jumpBufferTime = 0.1f;

    public bool canJump
    {
        get { return characterController.isGrounded; }
    }

    void Start()
    {
        characterController = GetComponent<CharacterController2D>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveVector = new Vector2(context.ReadValue<Vector2>().x, 0f);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        StartCoroutine(JumpTimer());
    }

    private void DoJump()
    {
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravityValue);
    }

    private IEnumerator JumpTimer()
    {
        float timeElapsed = 0f;
        while (timeElapsed < jumpBufferTime)
        {
            if (canJump)
            {
                DoJump();
                yield break;
            }

            yield return new WaitForFixedUpdate();
            timeElapsed += Time.fixedDeltaTime;
        }
    }

    void FixedUpdate()
    {
        if (characterController.isGrounded)
        {
            // Applying slight downward velocity to keep grounded value stable
            if (velocity.y < -2f)
                velocity.y = -2f;
        }

        // Apply gravity
        velocity.y += gravityValue * Time.deltaTime;

        Vector2 finalMove = velocity + moveVector * moveSpeed;
        characterController.move(finalMove * Time.deltaTime);
    }
}
