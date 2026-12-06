using UnityEngine;

/// <summary>
/// This script handles and controls the horizontal patrol movments of an enemy using the Rigidbody2D component.
/// We utilize raycasts to detect the distance we are to our walls and if we are out of ground or there is a ledge ahead of 
/// its movment direction. When the wall or ledge has been detected we will flip or reverse the enemys direction to move the opposite way.
/// Then we change which way the sprite is facing.
/// - Carl Robinson (CJ)
/// </summary>

public class EnemyMovement : MonoBehaviour
{
    // ----- DECLARE VARIABLES ----- //

    [Header("Refrences")]
    [SerializeField] private Rigidbody2D rigidBody;           // Control the enemy physics
    [SerializeField] private SpriteRenderer spriteRenderer;   // Control enemies sprites
    [SerializeField] private Collider2D enemyCollider;        // Provide the enemys boundaries
    [SerializeField] private Transform colliderPivot;         // Grab the pivot point of all colliders to flip them
    [SerializeField] private LayerMask onGround;              // Raycasts to check which layer we are on

    [Header("Enemy Movement Settings")]
    [SerializeField] private float speed = 3f;                // How fast the enemy can move
    [SerializeField] private int startDirection = -1;         // Which direction the enemy can intially move
    [SerializeField] private bool stayOnLedges = true;        // Determines wheather the enemy turns around on at ledges

    [Header("Detection Settings")]
    [SerializeField] private float wallCheckDistance = 0.1f;  // Distance to a Wall, how far the ray can travel
    [SerializeField] private float ledgeCheckDistance = 0.2f; // Distance to a Ledge, how far the ray can travel

    public int currentDirection;                              // The direction the enemy is currently moving
    public bool canMove = true;                               // Bool to check whether we can move or not

    private void Start()
    {
        // Normalize the starting direction to be 1 or -1
        currentDirection = startDirection >= 0 ? 1 : -1;

        // Make the sprite face in its starting direction with the UpdateFacingDirection() Method
        UpdateFacingDirection();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (!canMove) return;

        // Method used to apply the movement
        EnemyMove();

        // Method to set the direction of the enemy
        SetDirection();
    }

    // ---- PUBLIC METHOD TO HAVE THE MELEE SCRIPT FACE IN THE RIGHT DIRECTION ---- //
    public void FacingDirection(int direction)
    {
        if (direction == 0) return;

        currentDirection = direction > 0 ? 1 : -1;
        UpdateFacingDirection();
    }

    // ---- ENEMY MOVEMENT ---- //
    private void EnemyMove()
    {
        // Stores the applied velocity of the Ridgidbody2D
        Vector2 movement = rigidBody.linearVelocity;

        // Apply the horizontal movement
        movement.x = speed * currentDirection;

        // Apply the new velocity
        rigidBody.linearVelocity = movement;
    }

    // ----- SET THE DIRECTION THE ENEMY WILL BE FACEING, EITHER LEFT OR RIGHT ----- //
    private void SetDirection()
    {
        // Check if a wall is ahead of the enemy or infront of them
        bool wallAhead = IsWallAhead();

        // Check if the ground exists ahead or infront of the enemy
        bool groundAhead = true;
        
        if (stayOnLedges)
        {
            groundAhead = IsLedgeAhead();
        }

        // Turn around when a wall or ledge is detected
        if (wallAhead || (stayOnLedges && !groundAhead))
        {
            currentDirection *= -1;

            UpdateFacingDirection();
        }
    }

    // ----- WALL DETECTION METHOD ---- //
    private bool IsWallAhead()
    {
        // Retreve the world-space bounds of the enemys collider
        Bounds bounds = enemyCollider.bounds;

        // Start the ray from the center of the enemy
        Vector2 origin = bounds.center;

        // Decide which direction the ray should be traveling
        Vector2 direction = currentDirection > 0 ? Vector2.right : Vector2.left;

        // Length of the ray will include half of the enemys width
        float rayLength = bounds.extents.x + wallCheckDistance;

        // Detect the walls
        return Physics2D.Raycast(origin, direction, rayLength, onGround);
    }

    // ----- LEDGE DETECTION METHOD ----- //
    private bool IsLedgeAhead()
    {
        // Retreve the world-space bounds of the enemys collider
        Bounds bounds = enemyCollider.bounds;

        // Set the rays position to the edge of the enemy
        Vector2 origin = new Vector2(currentDirection > 0 ? bounds.max.x : bounds.min.x, bounds.min.y + 0.05f);

        // have the ray travle downwards now from the edge of the enemy
        Vector2 direction = Vector2.down;

        return Physics2D.Raycast(origin, direction, ledgeCheckDistance, onGround);
    }

    // ----- UPDATE THE SPRITES DIRECTION ----- //
    private void UpdateFacingDirection()
    {
        // Sprite assumtion that it will always be faceing right
        spriteRenderer.flipX = currentDirection > 0;

        // Flipp the colliders positions using the pivot point
        Vector3 scale = colliderPivot.localScale;

        scale.x = currentDirection < 0 ? 1f : -1f;

        colliderPivot.localScale = scale;
    }
}
