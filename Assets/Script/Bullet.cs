using UnityEngine;

public class Bullet : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 3f); // Удалить через 3 секунды, если никуда не попала
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Enemy"))
        {
            // Здесь можно вызвать метод получения урона у врага
            Destroy(gameObject);
        }
    }
}
