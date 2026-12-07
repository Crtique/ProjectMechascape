using UnityEngine;

/// <summary>
/// This script was made by CJ Robinson. This script handles all of the Collision Detection 
/// regarding taking damage or picking up item drops such as: Health, or Ammo. This script also 
/// deals damage to the player when it get hit by the gunner enemy.
/// If you make any changes please mark them here:
/// 
/// </summary>

public class CollisionDetector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PistolShooting ps;         // Pistol Shooting script
    [SerializeField] private HealthSystem hs;           // Player Health System script
    [SerializeField] private EnemyHealthSystem ehs;     // Enemy Health System script

    private readonly int ammo = 10; // Number that the ammunition provides
    private readonly int heal = 10;

    private readonly int damage = 10;



    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Pick Up Ammo
        if (gameObject.CompareTag("Player") && collision.CompareTag("AmmoDrop"))
        {
            ps.UpdateAmmoReserve(ammo);
            Destroy(collision.gameObject);
        }

        // Pick up Health
        else if (gameObject.CompareTag("Player") && collision.CompareTag("HealthDrop"))
        {
            hs.Heal(heal);
            Destroy(collision.gameObject);
        }

        // Deal damage to player when the gunner shoots them
        else if (gameObject.CompareTag("Player") && collision.CompareTag("Projectile"))
        {
            hs.TakeDamage(damage);
            Destroy(collision.gameObject);
        }

        // Spike deals damage to player
        else if (gameObject.CompareTag("Player") && collision.CompareTag("Obstacle"))
        {
            hs.TakeDamage(damage);
            Debug.Log("Spike hit");
        }

        else if (gameObject.CompareTag("Bullet") && collision.CompareTag("BulletObstruction"))
        {
            Destroy(this.gameObject);
        }

        #region ENEMY DAMAGE

        // Deal Damage to the Gunner enemy
        if (gameObject.CompareTag("RangedEnemy") && collision.CompareTag("Bullet"))
        {
            ehs.EnemyTakeDamage(damage);
            Destroy(collision.gameObject);
            Debug.Log("RangedEnemy Took Damage!");
        }
        // Kick Damage
        else if (gameObject.CompareTag("RangedEnemy") && collision.CompareTag("KickCollider"))
            ehs.EnemyTakeDamage(damage);


        // Deal Damage to the Turret Dog Enemy
        if (gameObject.CompareTag("TurrentEnemy") && collision.CompareTag("Bullet"))
        {
            ehs.EnemyTakeDamage(damage);
            Destroy(collision.gameObject);
            Debug.Log("Turret Took Damage!");
        }
        // Kick Damage
        else if (gameObject.CompareTag("TurrentEnemy") && collision.CompareTag("KickCollider"))
            ehs.EnemyTakeDamage(damage);


        // Deals Damage to the Claw enemy
        if (gameObject.CompareTag("MeleeEnemy") && collision.CompareTag("Bullet"))
        {
            ehs.EnemyTakeDamage(damage);
            Destroy(collision.gameObject);
            Debug.Log("MeleeEnemy Took Damage!");
        }
        // Kick Damage
        else if (gameObject.CompareTag("MeleeEnemy") && collision.CompareTag("KickCollider"))
            ehs.EnemyTakeDamage(damage);

        #endregion
    }
}
