using UnityEngine;

[RequireComponent(typeof(Renderer))]
[RequireComponent(typeof(Rigidbody))]
public class Cube : MonoBehaviour
{
    private Renderer _renderer;
    private Rigidbody _rigidbody;

    public bool IsTouchedPlatform { get; private set; } = false;

    public Rigidbody Rigitbody => _rigidbody;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void SetColor(Color color) => _renderer.material.color = color;

    public void OnTouchedPlatform() => IsTouchedPlatform = true;

    public void ResetTouchedPlatform() => IsTouchedPlatform = false;
}
