using UnityEngine;

public class Bullet : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public float damage;
    public float vampireForce;
    
    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Enemy"))
        {
            if(vampireForce != 0)
                playerHealth.ChangeHP(vampireForce * -1);
            hitInfo.GetComponent<EnemyHealth>().GetDamage(damage);
            Destroy(gameObject);
        }
    }
}
