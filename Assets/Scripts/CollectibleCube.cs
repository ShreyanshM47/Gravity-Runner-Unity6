using UnityEngine;

public class CollectibleCube : MonoBehaviour
{
    public LevelManager manager;

    private void Start()
    {
        if (manager == null)
        {
            manager = FindFirstObjectByType<LevelManager>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Cube hit by: " + other.name + " with tag: " + other.tag);

        if (other.CompareTag("Player"))
        {
            if (manager != null)
            {
                manager.CollectCube();
                Debug.Log("Collection successful!");
                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("Manager reference is missing on the cube!");
            }
        }
    }
}