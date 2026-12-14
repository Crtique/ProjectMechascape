using System.Collections;
using UnityEngine;

public class RaycastEnemyShooting : MonoBehaviour
{
    [Header("Refrances")]
    [SerializeField] private Transform shootPoint;
    [SerializeField] private Transform playerTarget;
    [SerializeField] private LineRenderer lr;
    private HealthSystem health;

    [Header("Shooting Settings")]
    [SerializeField] private float range;
    [SerializeField] private float fireRate;
    [SerializeField] private int damage;
    [SerializeField] private LayerMask hitMask;
    [SerializeField] private float chargeTime = 0.25f;
    private bool isCharging;

    private float nextFireTime;

    private void Awake()
    {
        health = FindFirstObjectByType<HealthSystem>();

        // Auto assign Player Transform
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTarget = player.transform;
            Debug.Log($"targetOnAwake:{playerTarget.name}", playerTarget);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        DetectPlayer();
    }

    // ---- Player Detection ---- //
    void DetectPlayer()
    {
        if (playerTarget == null) return;
        Debug.Log($"aimingAt:{playerTarget.name}{playerTarget.position}", playerTarget);
        
        // Calculate the direction to our player character
        Vector2 direction = (playerTarget.position - shootPoint.position).normalized;

        // Cast a ray from the shooting point to the player within its maxium range
        RaycastHit2D hit = Physics2D.Raycast(shootPoint.position, direction, range, hitMask);

        // Debug visualization so we can see what is happening
        Debug.DrawRay(shootPoint.position, direction * hit.distance, Color.green);

        if (hit.collider != null)
        {
            // We have a line of sight if our first hit is out player
            if (hit.collider.CompareTag("Player"))
            {
                Debug.DrawRay(shootPoint.position, direction * hit.distance, Color.red);

                // Check cooldown time
                if ( Time.time > nextFireTime && !isCharging)
                {
                    StartCoroutine(Shoot(direction));
                }
            }
        }
    }


    // Shooting the Ray
    IEnumerator Shoot(Vector2 direction)
    {
        isCharging = true;
        lr.enabled = true;
        lr.startWidth = lr.endWidth = 0.15f;
        float timer = 0f;
        float lockTime = 0.15f;

        //Handles charge delay
        while (timer < chargeTime)
        {
            if(timer < chargeTime - lockTime)
            {
                direction = ((Vector2)playerTarget.position - (Vector2)shootPoint.position).normalized;
            }
            lr.SetPosition(0, shootPoint.position);
            lr.SetPosition(1, (Vector2)shootPoint.position + direction * range);
            timer += Time.deltaTime;
            yield return null;
        }

        RaycastHit2D hit = Physics2D.Raycast(shootPoint.position, direction, range, hitMask);

        Vector2 endPoint = hit.collider != null ? hit.point : (Vector2)shootPoint.position + direction * range;

        DealDamage(hit);

        lr.startWidth = lr.endWidth = 0.5f;

        // apply visuals
        if (lr != null)
        {
            StartCoroutine(RenderLaserTracer(endPoint));
        }

        nextFireTime = Time.time + fireRate;
        isCharging = false;
    }

    //Deals damage to the player if they are hit by the Ray Cast
    void DealDamage(RaycastHit2D hit)
    {
        if (hit.collider == null) return;

        health = hit.collider.GetComponentInParent<HealthSystem>();

        if (health == null) return;

        health.TakeDamage(damage);
    }

    private IEnumerator RenderLaserTracer(Vector2 hitPoint)
    {
        lr.enabled = true;
        
        // Set LineRender Positions
        lr.SetPosition(0, shootPoint.position);
        lr.SetPosition(1, hitPoint);

        // keep the laser visible for a half second
        yield return new WaitForSeconds(0.5f);
        lr.enabled = false;
    }




}
