using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage;
    public float vampireForce;
    
    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Enemy"))
        {
            hitInfo.GetComponent<EnemyHealth>().GetDamage(damage);
            Destroy(gameObject);
        }
    }
}
