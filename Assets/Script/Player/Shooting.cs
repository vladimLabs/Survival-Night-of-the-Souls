using UnityEngine;

public class Shooting : MonoBehaviour
{
    [SerializeField] private float range = 10f;       // ������ ������ ������
    [SerializeField] private float fireRate = 1f;    // ��������� � �������
    [SerializeField] private GameObject bulletPrefab; // ������ ����
    [SerializeField] private Transform firePoint;     // ������ �������� ����

    private float nextFireTime;

    void Update()
    {
        GameObject target = FindClosestEnemy();

        if (target != null && Time.time >= nextFireTime)
        {
            Shoot(target);
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    GameObject FindClosestEnemy()
    {
        // ���� ��� ������� � ����� "Enemy"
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

    void Shoot(GameObject target)
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // ���������� ���� � ������� �����
        Vector2 direction = (target.transform.position - firePoint.position).normalized;
        bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * 15f; // 15f - �������� ����
    }
}
