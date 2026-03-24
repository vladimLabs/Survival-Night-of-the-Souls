using UnityEngine;

public class Shooting : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private float range = 10f;       
    [SerializeField] private float fireRate = 1f;   
    [SerializeField] private GameObject bulletPrefab; 
    [SerializeField] private Transform firePoint;
    [SerializeField] private float damage;
    [SerializeField] private float vampireForce;

    private float nextFireTime;

    private void Update()
    {
        GameObject target = FindClosestEnemy();

        if (target != null && Time.time >= nextFireTime)
        {
            Shoot(target);
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    private GameObject FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject closest = null;
        float minDistance = range;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = enemy;
            }
        }
        return closest;
    }

    private void Shoot(GameObject target)
    {
        Bullet bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation).GetComponent<Bullet>();
        
        bullet.damage = damage;
        bullet.vampireForce = vampireForce;
        bullet.playerHealth = playerHealth;
        Vector2 direction = (target.transform.position - firePoint.position).normalized;
        bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * 15f; 
    }

    public void SetSpeed(float speed)
    {
        if (fireRate <= 3f)
        {
            fireRate += speed;
        }
    }

    public void SetDamage(float damage)
    {
        this.damage += damage;
    }

    public void SetVampireForce(float vampireForce)
    {
        this.vampireForce += vampireForce;
    }
}
