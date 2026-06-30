using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Renderer))]
public class Spawner : MonoBehaviour
{
    [SerializeField] private Cube _prefabe;
    [SerializeField] private Transform _spawnArea;
    [SerializeField] private float _repeatRate = 0.5f;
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
            actionOnRelease: (cube) => cube.gameObject.SetActive(false),
            actionOnDestroy: (cube) => Destroy(cube.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize);
    }

    private void Start()
    {
        InvokeRepeating(nameof(GetCube), 0f, _repeatRate);
    }

    private void ActionOnGet(Cube cube)
    {
        cube.TouchedPlatforml += ReturnToPool;
        cube.transform.SetPositionAndRotation(GetRandomStartPosition(), Quaternion.identity);
        cube.SetColor(Color.white);
        cube.Rigitbody.angularVelocity = Vector3.zero;
        cube.Rigitbody.velocity = Vector3.zero;
        cube.gameObject.SetActive(true);
    }

    private void ReturnToPool(Cube cube)
    {
        cube.TouchedPlatforml -= ReturnToPool;
        _pool.Release(cube);
    }

    private void GetCube()
    {
        _pool.Get();
    }

    private Vector3 GetRandomStartPosition()
    {
        Bounds boundsSpawnerPlatform = _renderer.bounds;

        float randomX = Random.Range(boundsSpawnerPlatform.max.x, boundsSpawnerPlatform.min.x);
        float randomZ = Random.Range(boundsSpawnerPlatform.max.z, boundsSpawnerPlatform.min.z);
        float positionY = boundsSpawnerPlatform.center.y;

        return new Vector3(randomX, positionY, randomZ);
    }
}
