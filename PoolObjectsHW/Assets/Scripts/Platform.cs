using UnityEngine;

public class Platform : MonoBehaviour
{
    [SerializeField] private Spawner _spawner;

    private void OnTriggerEnter(Collider other)
    {
        Cube cube = other.GetComponent<Cube>();

        if (cube != null && cube.IsTouchedPlatform == false)
        {
            cube.OnTouchedPlatform();
            StartCoroutine(_spawner.ReturnToPool(cube));
        }           
    }
}
