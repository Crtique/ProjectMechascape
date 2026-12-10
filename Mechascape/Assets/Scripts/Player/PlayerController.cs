using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    //------------ DECLARE VARIABLES ------------//
    [Header("Player Settings")]
    [SerializeField] private float moveSpeed; 
    [SerializeField] private float jumpHeight;
    [SerializeField] private Transform parryPivot;
    private Animator anim;


    [Header("GroundSlamming Control")]
    [SerializeField] private float fallSpeed;
    [SerializeField] private float groundSlamDamage;

    private bool canGroundSlam = true;
    public bool isGroundSlamming;
    private bool hasDealtGroundSlamDamage = false;

    private float groundSlamCoolDown = 0.1f;


    [Header("Dashing Seetings")]
    [SerializeField] float dashingPower;

    [Header("Dash UI")]
    [SerializeField] private UnityEngine.UI.Image dashUI;

    // Dashing Variables
    private bool canDash = true;
    private bool isDashing;

    private float dashingTime = 0.2f;
    private float dashingCooldown = 1f;


    [Header("Ground Control")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private Transform groundCheck;


    private float moveX;
    private bool isFacingRight = false;

    // --- Objects On player --- //
    private Rigidbody2D rb;

    [Header("References")]
    [SerializeField] private TrailRenderer tr;
    [SerializeField] private SpriteRenderer playerSprite;
    [SerializeField] private WeaponKnockback wkb;
    [SerializeField] private HealthSystem healthSystem;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (healthSystem == null)
        {
            healthSystem = GetComponent<HealthSystem>();
        }

        GameObject dashBarObj = GameObject.Find("DashIcon");
        if (dashBarObj != null)
        {
            dashUI = dashBarObj.GetComponent<Image>();
        }
    }

    private void Update()
    {
        if (isDashing == true)
        {
            return;
        }
        
        Inputs();
        FlipSprite();
    }

    //----- HANDLE ALL THE PHYSICS MOVEMENT -----//
    private void FixedUpdate()
    {
        if (isDashing == true)
            return;

        // Affect player with knockback without canceling the normal movement instantly
        if (wkb != null && wkb.IsKnockedBack)
            return;

        // Move Player
        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

        // Determines what animation plays
        if(Mathf.Abs(rb.linearVelocity.x) > 0.1f && IsGrounded())
        {
            anim.SetBool("isMove", true);
        }
        else{
            anim.SetBool("isMove", false);
        }
    }

    private bool IsGrounded()
    {
        float radius = 0.2f;

        return Physics2D.OverlapCircle(groundCheck.position, radius, groundMask);
    }

    #region PLAYER CONTROLS

    // Player Inputs Function
    void Inputs()
    {
        // Get X axis inputs
        moveX = Input.GetAxisRaw("Horizontal");

        #region Dash Input
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            StartCoroutine(Dash());
        }
        #endregion

        #region JUMPING INPUTS
        // If pressing space do a small jump
        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            anim.SetBool("onGround", false);
            anim.SetBool("canSlam", true);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpHeight);
        }
        else
        {
            anim.SetBool("canSlam", false);
            anim.SetBool("onGround", true);
        }
        #endregion 

        #region GROUNDSLAMMING INPUTS

        // GroundSlamming Input
        if (!IsGrounded() && Input.GetKeyDown(KeyCode.LeftControl) && canGroundSlam && !isGroundSlamming)
        {
            StartCoroutine(GroundSlamming());
        }

        #endregion
    }

    //----- FLIP THE DIRECTION OF THE SPRITE BASED ON WHERE IT IS LOOKING -----//
    void FlipSprite()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (mousePos.x > transform.position.x)
            isFacingRight = true;
        else
            isFacingRight = false;

        playerSprite.flipX = !isFacingRight;

        // Flip Parry Collider
        Vector3 scale = parryPivot.localScale;

        if (isFacingRight)
        {
            scale.x = Mathf.Abs(scale.x);
        }
        else
        {
            scale.x = -Mathf.Abs(scale.x);
        }

        parryPivot.localScale = scale;
    }

    #endregion

    #region DASHING CONTROL

    // Coroutine that manages all of our Dashing control
    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;

        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;

        float dashingDirection = moveX != 0 ? moveX : (isFacingRight ? 1f : -1f);

        rb.linearVelocity = new Vector2(dashingDirection * dashingPower, 0f);

        tr.emitting = true;

        // Dash UI becomes empty
        dashUI.fillAmount = 0f;

        yield return new WaitForSeconds(dashingTime);

        tr.emitting = false;

        rb.gravityScale = originalGravity;
        isDashing = false;

        // Cooldown UI refills
        float cooldownTimer = 0f;

        while (cooldownTimer < dashingCooldown)
        {
            cooldownTimer += Time.deltaTime;

            dashUI.fillAmount = cooldownTimer / dashingCooldown;

            yield return null;
        }

        dashUI.fillAmount = 1f;
        canDash = true;
    }

    #endregion

    #region GROUNDSLAMMING CONTROL
    
    // Groundslamming Coroutine
    private IEnumerator GroundSlamming()
    {
        anim.SetBool("canSlam", true);
        canGroundSlam = false;
        isGroundSlamming = true;
        hasDealtGroundSlamDamage = false;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

        rb.AddForce(Vector2.down * fallSpeed, ForceMode2D.Impulse);

        tr.emitting = true;

        // Keep checking if the player is ground or not
        while (!IsGrounded())
        {
            yield return null;
        }

        // Stop Groundslamming
        tr.emitting = false;
        isGroundSlamming = false;

        // Deal damage when hitting the ground
        if (!hasDealtGroundSlamDamage)
        {
            hasDealtGroundSlamDamage = true;
            GroundSlammingDamage(groundSlamDamage);
        }


        yield return new WaitForSeconds(groundSlamCoolDown);
        canGroundSlam = true;
    }

    public void GroundSlammingDamage(float damage)
    {
        Debug.Log($"GROUND HIT!!! DAMAGE: {damage}");
    }
    
    #endregion
}
