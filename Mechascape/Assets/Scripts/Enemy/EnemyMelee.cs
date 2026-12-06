using UnityEngine;

/// <summary>
/// This script handles all of the enemys animations and player targeting for attacking.
/// We have animaiton events which are called inside of the enemys animator, these methods that are called are at the bottom of the script
/// - Carl Robinson (CJ)
/// </summary>
/// 
public class EnemyMelee : MonoBehaviour
{
    [Header("Refrences")]
    [SerializeField] private Rigidbody2D rb;                // Get the physics component of our enemy object
    [SerializeField] private EnemyMovement enemyMovement;   // Grab our movment script for the enemy
    [SerializeField] private Transform rayCast;             // Position where the enemies detection ray starts

    [Header("Detection Settings")]
    [SerializeField] private LayerMask rayCastMask;         // which layer to detect
    [SerializeField] private float rayCastLength;           // how far the enemy can see the player
    [SerializeField] private float attackDistance;          // Minimum distance required for attack

    [Header("Combat Settings")]
    [SerializeField] private float moveSpeed;               // enemy move speed
    [SerializeField] private float attackCooldown;                     // Time Between Attacks
    [SerializeField] private int damage = 10;               // variable for setting up damage


    
    private RaycastHit2D hitPlayer;         // Stores the last known location or position of the most recent raycast
    private GameObject target;              // Holds the player object
    private Animator anim;                  // Holds the enemys animator
    private HealthSystem hs;                // Grab the player HealthSystem

    private float distance;                 // Stores distance between enemy and Player
    private float cooldownTimer;            // Stores the orignal attak cooldown

    private bool isAttacking;               // Track whether the enemy is attacking or not
    private bool canSeePlayer;              // Checks if we can see the player
    private bool isOnCooldown;              // Checks if the enemy is has attacked and is "cooling down"

    void Awake()
    {
        // Stores initial value of tba
        cooldownTimer = attackCooldown; 

        // Get the animator that is attached to the enemy
        anim = GetComponent<Animator>();

        // Find the HealthSystem in the scene
        hs = FindFirstObjectByType<HealthSystem>();

        // Auto assignments
        rb = GetComponent<Rigidbody2D>();
        enemyMovement = GetComponent<EnemyMovement>();
    }
    
    void Update()
    {
        // If we have no player to interact with
        if (target == null) return;

        // Check for it the enemy is able to see the player or not
        canSeePlayer = CanSeePlayer();

        if (!canSeePlayer)
        {
            anim.SetBool("canWalk", false);
            return;
        }

        // Update the distance from the enemy to the player
        distance = Vector2.Distance(transform.position, target.transform.position);

        // Update the attack cooldown once it is active or is active
        UpdateCooldown();

        if (distance > attackDistance)
        {
            // Player is far away to attack
            anim.SetBool("canWalk", true);

            // Cancle the attack if the player moves out of range
            if (isAttacking)
            {
                isAttacking = false;
                anim.SetBool("Attack", false);
            }
        }
        else
        {
            // Player is close to the enemy to attack
            anim.SetBool("canWalk", false);

            if (!isAttacking && !isOnCooldown)
            {
                Attack();
            }
        }
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        if (!canSeePlayer)
        {
            StopMoving();
            return;
        }

        if (distance <= attackDistance)
        {
            StopMoving();
            return;
        }

        ChaseThePlayer();
    }

    void OnTriggerEnter2D(Collider2D trig)
    {
        if (!trig.CompareTag("Player")) return;

        target = trig.gameObject;

        // Disable the enemy movement
        enemyMovement.canMove = false;
    }
    private void OnTriggerExit2D(Collider2D trig)
    {
        if (trig.gameObject != target) return;

        // clear the target and return to its movement/partoling state
        target = null;
        canSeePlayer = false;

        // Reset State
        isAttacking = false;
        isOnCooldown = false;
        cooldownTimer = 0f;

        // Animation Reset
        anim.SetBool("Attack", false);
        anim.SetBool("canWalk", true);

        StopMoving();

        enemyMovement.canMove = true;
    }

    // ---- BOOLEAN METHOD FOR SEEING THE PLAYER ---- //
    private bool CanSeePlayer()
    {
        Vector2 direction = (target.transform.position - rayCast.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(rayCast.position, direction, rayCastLength, rayCastMask);

        return hit.collider != null && hit.collider.CompareTag("Player");
    }

    // ---- METHOD TO CHASE THE PLAYER ---- //
    private void ChaseThePlayer()
    {
        float direction = Mathf.Sign(target.transform.position.x - transform.position.x);

        // Move us horizontally using the Rigidbody2D
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        // Face the player
        enemyMovement.FacingDirection((int)direction);
    }

    // ---- METHOD THAT STOPS US FROM MOVING WHEN WE ARE ATTACKING ---- //
    private void StopMoving()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }
    
    // Method that handles all of the attack animation
    private void Attack()
    {
        isAttacking = true; // Checks if the enemy is still capable of attacking

        anim.SetBool("canWalk", false);
        anim.SetBool("Attack", true);
    }

    // Update the cooldown
    private void UpdateCooldown()
    {
        if (!isOnCooldown) return;
        cooldownTimer -= Time.deltaTime;

        if (cooldownTimer <= 0f)
        {
            isOnCooldown = false;
            cooldownTimer = 0f;
        }
    }

    // Called by an anmiation event at the end of the attack
    public void TriggerCooling()
    {
        if (!isAttacking) return;

        isAttacking = false;
        isOnCooldown = true;
        cooldownTimer = attackCooldown;

        anim.SetBool("Attack", false);
    }

    // Called outside of this script inside of the claw enemies animator using and animation event
    public void DealDamage()
    {
        if (hs == null || target == null) return;

        distance = Vector2.Distance(transform.position, target.transform.position);

        if (distance <= attackDistance)
        {
            hs.TakeDamage(damage);
            Debug.Log("PLayer took" + damage);
        }
    }
}