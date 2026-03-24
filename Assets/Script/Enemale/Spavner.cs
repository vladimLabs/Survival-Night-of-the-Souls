using NUnit.Framework;
using System.Collections;
using UnityEngine;

public class Spavner : MonoBehaviour
{
    [SerializeField] private GameObject _enemy;
    [SerializeField] private List<Transform> _transformList;

    private void Start()
    {
        StartCoroutine(Timer());
    }

    private IEnumerator Timer()
    {
        yield return new WaitForSeconds(2f);
        GameObject _enemy = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
