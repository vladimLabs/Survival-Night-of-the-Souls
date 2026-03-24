using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float health;
    public PlayerExpController playerExpController;

    public void GetDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            playerExpController.AddXP(15f);
            Destroy(gameObject); 
        }
    }
}
