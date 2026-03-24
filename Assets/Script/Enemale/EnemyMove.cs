using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    [SerializeField] private Transform player; // Ссылка на игрока
    [SerializeField] private float speed = 3f; // Скорость врага

    private void Update()
    {
        if (player != null)
        {
            // Плавно двигаемся к игроку
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);

            // (Опционально) Поворот к игроку
            if (player.position.x > transform.position.x)
                transform.localScale = new Vector3(1, 1, 1);
            else
                transform.localScale = new Vector3(-1, 1, 1);
        }
    }
}
