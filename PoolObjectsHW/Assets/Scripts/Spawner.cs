using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Renderer))]
public class Spawner : MonoBehaviour
{
    [SerializeField] private Cube _prefabe;
    [SerializeField] private Transform _spawnArea;
    [SerializeField] private float _repeatRate = 1f;
    [SerializeField] private int _poolCapacity = 30;
    [SerializeField] private int _poolMaxSize = 30;

    private Renderer _renderer;
    private ObjectPool<Cube> _pool;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();

        _pool = new ObjectPool<Cube>(
            createFunc: () => Instantiate(_prefabe),
            actionOnGet: (cube) => ActionOnGet(cube),

            );
    }

    private void ActionOnGet(Cube cube)
    {
        cube.transform.position = GetRandomSpawnPosition();
        cube.ResetColor();
        cube.Rigitbody.velocity = Vector3.zero;
        cube.gameObject.SetActive(true); //Разобраться с этим, проблема в том , что это не игровой обьект, гдето в прошлом дз есть ответ
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Bounds boundsSpawnerPlatform = _renderer.bounds;

        float randomX = Random.Range(boundsSpawnerPlatform.max.x, boundsSpawnerPlatform.min.x);
        float randomZ = Random.Range(boundsSpawnerPlatform.max.z, boundsSpawnerPlatform.min.z);
        float positionY = boundsSpawnerPlatform.center.y;

        return new Vector3(randomX, positionY, randomZ);
    }
}
