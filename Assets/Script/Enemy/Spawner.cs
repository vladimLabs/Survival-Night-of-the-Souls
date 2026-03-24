using NUnit.Framework;
using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject[] _enemy;
    [SerializeField] private Transform[] _transformList;
    [SerializeField] private PlayerExpController playerExpController;
    [SerializeField] private float delay = 2;
    private EnemyMove _enemyMove;
    private void Start()
    {
        StartCoroutine(Timer());
    }

    private IEnumerator Timer()
    {
        yield return new WaitForSeconds(delay);
        if (delay > 0.2f)
        {
            delay -= 0.005f;
        }
        int indexSp = Random.Range(0, _transformList.Length);
        int enemyIndex = Random.Range(0, _enemy.Length);
        _enemyMove = Instantiate(_enemy[enemyIndex], _transformList[indexSp].position, _transformList[indexSp].rotation).GetComponent<EnemyMove>();
        _enemyMove.player = player;
        _enemyMove.GetComponent<EnemyHealth>().playerExpController = playerExpController;
        StartCoroutine(Timer());
    }
}
