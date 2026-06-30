using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
[RequireComponent(typeof(Rigidbody))]
public class Cube : MonoBehaviour
{
    private Renderer _renderer;
    private Rigidbody _rigidbody;

    public event Action<Cube> TouchedPlatforml;

    public Rigidbody Rigitbody => _rigidbody;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Platform platform;

        if (other.TryGetComponent<Platform>(out platform))
        {
            StartCoroutine(TouchOnPlatform());
        }
    }

    private IEnumerator TouchOnPlatform()
    {
        SetColor(Color.red);

        yield return new WaitForSeconds(GetRandomLifeTime());

        TouchedPlatforml?.Invoke(this);
    }

    private float GetRandomLifeTime()
    {
        float minValue = 2;
        float maxValue = 7;

        return UnityEngine.Random.Range(minValue, maxValue);
    }

    public void SetColor(Color color) => _renderer.material.color = color;
}
