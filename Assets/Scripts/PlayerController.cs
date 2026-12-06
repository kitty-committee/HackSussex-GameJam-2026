using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance { get; private set; }

    public ParticleSystem runningParticles;
    public ParticleSystem waterParticles;
    public GameObject dashParticles;

    private Vector2 velocity = Vector2.zero;
    private Vector2 moveInput = Vector2.zero;
    private CharacterController2D characterController;
    private AttackHandler attackHandler;
    private new SpriteRenderer renderer;
    private Animator animator;
    private bool inAir;
    private bool dashing = false;
    private int airborneDashCount = 0;
    private bool rushing = false;
    private bool coyote = false;

    public float moveSpeed = 1f;
    public float moveAcceleration = 1f;
    public float drag = 1f;
    public float gravityValue = -9.81f;
    public float jumpHeight = 5f;
    public float playerHeight = 2f;
    public float jumpBufferTime = 0.1f;
    public Vector2 dashForce = Vector2.one;
    public float wallJumpAngle = 45f;
    public float pogoRadius = 5f;
    public float pogoAngleTolerance = 30f;
    public float pogoSpeed = 5f;
    public float pogoMaxTime = 5f;
    public Vector2 wallJumpModifier = Vector2.one;
    public float coyoteTime = 0.1f;

    [HideInInspector]
    public bool isStone = false;

    [HideInInspector]
    public bool isWater = false;

    [SerializeField]
    private List<AudioClip> jumpSound;

    [SerializeField]
    private List<AudioClip> dashSound;

    [SerializeField]
    private List<AudioClip> landSound;

    [SerializeField]
    private List<AudioClip> wetSound;

    [SerializeField]
    private List<AudioClip> stoneSound;

    [SerializeField]
    private List<AudioClip> fireAudio;

    [Header("Element abilities")]
    public bool wind = false;
    public bool fire = false;
    public bool stone = false;
    public bool water = false;

    [SerializeField]
    private List<AudioClip> waterSound;

    [SerializeField]
    public Vector3 respawnPoint;

    [SerializeField]
    private RawImage Black;

    [SerializeField]
    private List<AudioClip> stepSound;

    [SerializeField]
    private float footstepPeriod;

    private float footstepCounter;

    public bool canJump
    {
        get
        {
            return (
                    characterController.isGrounded
                    || characterController.collisionState.left
                    || characterController.collisionState.right
                    || coyote
                )
                && !isWater
                && !isStone;
        }
    }

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        characterController = GetComponent<CharacterController2D>();
        renderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        attackHandler = GetComponent<AttackHandler>();
        footstepCounter = footstepPeriod;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
            StartCoroutine(JumpTimer());
    }

    private void DoJump()
    {
        if (
            (!characterController.collisionState.left && !characterController.collisionState.right)
            || (characterController.collisionState.left && characterController.collisionState.right)
            || characterController.isGrounded
        )
        {
            animator.SetTrigger("Jump");
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravityValue);
        }
        else
        {
            animator.SetTrigger("Wall Jump");
            SideJump(characterController.collisionState.left);
        }
    }

    private IEnumerator JumpTimer()
    {
        float timeElapsed = 0f;
        while (timeElapsed < jumpBufferTime)
        {
            if (canJump)
            {
                int randomIndex = Random.Range(0, jumpSound.Count);
                AudioClip randomSoundEffect = jumpSound[randomIndex];
                AudioSource.PlayClipAtPoint(randomSoundEffect, transform.position);
                DoJump();
                break;
            }

            yield return new WaitForFixedUpdate();
            timeElapsed += Time.fixedDeltaTime;
        }
    }

    private IEnumerator WaitForEndOfJump()
    {
        while (!characterController.isGrounded)
        {
            yield return null;
        }

        velocity = Vector2.zero;
    }

    private void SideJump(bool left)
    {
        moveInput = Vector2.zero;
        float v_comp = (Mathf.Sqrt(jumpHeight * -2f * gravityValue)) * (Mathf.Sqrt(2f) / 2f);
        velocity.x = v_comp * (left ? 1f : -1f) * wallJumpModifier.x;
        velocity.y = v_comp * wallJumpModifier.y;
        StartCoroutine(WaitForEndOfJump());
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (!wind || isWater || isStone)
            return;

        if (dashing)
            return;

        if (!characterController.isGrounded)
        {
            if (airborneDashCount > 0)
                return;
            else
                airborneDashCount++;
        }

        GameObject ps = Instantiate(
            dashParticles,
            transform.position,
            Quaternion.Euler(new Vector3(0f, renderer.flipX ? 0f : 180f, 0f))
        );
        StartCoroutine(KillParticleSystem(ps.GetComponent<ParticleSystem>()));

        velocity += new Vector2(dashForce.x * moveInput.x, dashForce.y * moveInput.y);
        int randomIndex = Random.Range(0, dashSound.Count);
        AudioClip randomSoundEffect = dashSound[randomIndex];
        AudioSource.PlayClipAtPoint(randomSoundEffect, transform.position);
    }

    private IEnumerator KillParticleSystem(ParticleSystem ps)
    {
        while (ps.isPlaying)
        {
            yield return null;
        }

        Destroy(ps.gameObject);
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (!fire || isWater || isStone)
            return;

        if (characterController.isGrounded)
        {
            bool leftFlipped = !renderer.flipX;
            Vector3 offset = new Vector3(2f * (leftFlipped ? -1f : 1f), 0f, 0f);
            Quaternion rotation = Quaternion.Euler(
                new Vector3(0f, 0f, 90f * (leftFlipped ? -1f : 1f))
            );
            int randomIndex = Random.Range(0, fireAudio.Count);
            AudioClip randomSoundEffect = fireAudio[randomIndex];
            AudioSource.PlayClipAtPoint(randomSoundEffect, transform.position);
            attackHandler.Attack(rotation, offset);
            return;
        }

        float inputAngle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, pogoRadius);
        GameObject target = null;
        foreach (Collider2D collider in colliders)
        {
            if (collider.gameObject.CompareTag("Enemy"))
            {
                Vector2 vec =
                    new Vector2(collider.transform.position.x, collider.transform.position.y)
                    - new Vector2(transform.position.x, transform.position.y);
                vec.Normalize();

                float enemyAngle = Mathf.Atan2(vec.y, vec.x) * Mathf.Rad2Deg;

                if ((enemyAngle - inputAngle) <= pogoAngleTolerance)
                {
                    target = collider.gameObject;
                    break;
                }
            }
        }

        if (target == null)
            return;

        bool left = (transform.position.x - target.transform.position.x) < 0;
        //transform.position = target.transform.position + (Vector3.up * playerHeight);

        StartCoroutine(DoPogoRush(target, left));
    }

    private IEnumerator DoPogoRush(GameObject target, bool left)
    {
        rushing = true;

        Vector3 targetPosition = target.transform.position + (Vector3.up * playerHeight);

        float timeElapsed = 0f;
        bool success = true;
        while ((targetPosition - transform.position).magnitude >= 1f)
        {
            Vector3 _v = targetPosition - transform.position;
            Vector2 targetVelocity = new Vector2(_v.x, _v.y);
            velocity = targetVelocity.normalized * pogoSpeed;

            yield return new WaitForFixedUpdate();

            timeElapsed += Time.fixedDeltaTime;
            if (timeElapsed >= pogoMaxTime || characterController.collisionState.hasCollision())
            {
                success = false;
                break;
            }
        }

        if (success)
        {
            SideJump(left);
            attackHandler.Attack(Quaternion.identity, Vector3.zero);
        }
        else
        {
            velocity = Vector2.zero;
        }

        rushing = false;
    }

    public void OnStone(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (!stone || isWater)
            return;

        isStone = !isStone;
        int randomIndex = Random.Range(0, stoneSound.Count);
        AudioClip randomSoundEffect = stoneSound[randomIndex];
        AudioSource.PlayClipAtPoint(randomSoundEffect, transform.position);
    }

    public void OnWater(InputAction.CallbackContext context)
    {
        if (isStone)
            return;

        if (!context.performed)
            return;

        if (!water)
            return;

        if (!isWater && waterParticles.isPlaying)
            return;

        isWater = !isWater;

        if (isWater)
        {
            transform.localScale = new Vector3(1f, 0.2f, 1f);
            if (!waterParticles.isPlaying)
                waterParticles.Play();
            int randomIndex = Random.Range(0, wetSound.Count);
            AudioClip randomSoundEffect = wetSound[randomIndex];
            AudioSource.PlayClipAtPoint(randomSoundEffect, transform.position);
        }
        else
        {
            transform.Translate(Vector3.up * 2f);
            transform.localScale = Vector3.one * 1.43f;
            if (waterParticles.isPlaying)
                waterParticles.Stop();
            int randomIndex = Random.Range(0, wetSound.Count);
            AudioClip randomSoundEffect = wetSound[randomIndex];
            AudioSource.PlayClipAtPoint(randomSoundEffect, transform.position);
        }
    }

    private IEnumerator CoyoteTime()
    {
        coyote = true;
        yield return new WaitForSeconds(coyoteTime);
        coyote = false;
    }

    void FixedUpdate()
    {
        animator.SetBool("Stone", isStone);

        if (characterController.isGrounded)
        {
            // Applying slight downward velocity to keep grounded value stable
            if (velocity.y < -2f)
                velocity.y = -2f;

            // Reset the airborneDashCount
            airborneDashCount = 0;
        }
        else if (characterController.collisionState.above)
        {
            velocity.y = 0f;
        }

        if (
            !characterController.isGrounded
            && characterController.collisionState.wasGroundedLastFrame
        )
        {
            StartCoroutine(CoyoteTime());
        }

        if (!isStone)
            velocity.x += moveInput.x * moveAcceleration * Time.fixedDeltaTime;
        velocity.x -= drag * velocity.x * Time.fixedDeltaTime;

        if (Mathf.Abs(velocity.x) <= 0.01f)
        {
            velocity.x = 0f;
        }

        // Apply gravity
        if (!rushing)
            velocity.y += gravityValue * Time.fixedDeltaTime;

        characterController.move(velocity * Time.fixedDeltaTime);

        if (velocity.x > 0)
        {
            renderer.flipX = true;
            runningParticles.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, -26.802f));
        }
        else if (velocity.x < 0)
        {
            renderer.flipX = false;
            runningParticles.transform.rotation = Quaternion.Euler(new Vector3(0f, 180f, -26.802f));
        }

        animator.SetFloat("Speed", Mathf.Abs(velocity.x));

        footstepCounter -= Mathf.Abs(velocity.x) * Time.fixedDeltaTime;
        if (footstepCounter < 0 && characterController.isGrounded)
        {
            if (isWater)
                AudioSource.PlayClipAtPoint(
                    waterSound[Random.Range(0, waterSound.Count)],
                    transform.position
                );
            else
                AudioSource.PlayClipAtPoint(
                    stepSound[Random.Range(0, stepSound.Count)],
                    transform.position
                );
            footstepCounter = footstepPeriod;
        }

        if (Mathf.Abs(velocity.x) >= 0.75f && characterController.isGrounded)
        {
            if (!runningParticles.isPlaying)
                runningParticles.Play();
        }
        else
        {
            if (runningParticles.isPlaying)
                runningParticles.Stop();
        }

        if (inAir)
        {
            if (characterController.isGrounded)
            {
                inAir = false;
                animator.SetTrigger("Land");
            }
        }
        else if (!characterController.isGrounded)
            inAir = true;

        animator.SetBool("Falling", velocity.y < 0 && !characterController.isGrounded && !isStone);
    }

    public IEnumerator respawn()
    {
        float alpha = 1.0f; //1 is opaque, 0 is transparent
        Color currColor = Black.color;
        float a = 0f;
        while (a <= 1f)
        {
            currColor.a = alpha;
            Black.color = currColor;
            a = a + 0.1f;
        }
        yield return new WaitForSeconds(2f);
        this.gameObject.transform.position = respawnPoint;
        alpha = 0f; //1 is opaque, 0 is transparent
        currColor = Black.color;
        a = 1f;
        while (a >= 0f)
        {
            currColor.a = alpha;
            Black.color = currColor;
            a = a - 0.1f;
        }
    }

    void Update()
    {
        Debug.DrawRay(transform.position, moveInput * pogoRadius, Color.green, Time.deltaTime);
    }

    void OnTriggerEnter2D(Collision2D col)
    {
        Debug.Log(col.gameObject.name);
    }
}
