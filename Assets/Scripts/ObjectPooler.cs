using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{

    [SerializeField] private GameObject tilePrefab;

    [SerializeField] private int poolSize;

    [SerializeField] private bool expandable;

    private Queue<GameObject> _pool = new Queue<GameObject>();

    private void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var obj = Instantiate(tilePrefab, transform); //instance, disappear and enqueue in pool

            obj.SetActive(false);

            _pool.Enqueue(obj);
        }
    }

    public GameObject GetObject(Vector3 position, Quaternion rotation) //get object from pool
    {
        GameObject instance;

        if (_pool.Count > 0)
        {
            instance = _pool.Dequeue();
        }
        else if (expandable)
        {
            instance = Instantiate(tilePrefab, transform);
        }
        else
        {
            return null;
        }

        instance.transform.SetPositionAndRotation(position, rotation);

        instance.SetActive(true);

        return instance;
    }

    public void RemoveObject(GameObject instance) //hide object
    {
        instance.SetActive(false);

        _pool.Enqueue(instance);
    }
}
