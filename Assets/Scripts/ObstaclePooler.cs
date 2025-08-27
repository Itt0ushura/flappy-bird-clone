using System.Collections.Generic;
using UnityEngine;

public class ObstaclePooler : MonoBehaviour
{
    [SerializeField] private List<GameObject> _prefabsList;


    [SerializeField] private List<GameObject> _avaliblePool = new List<GameObject>();

    public Queue<GameObject> _activePool = new Queue<GameObject>();

    void Awake()
    {
        for (int i = 0; i < _prefabsList.Count; i++)
        {
            var obj = Instantiate(_prefabsList[i], transform);

            obj.SetActive(false);

            _avaliblePool.Add(obj);
        }
    }

    public GameObject GetObstacle(Vector3 position, Quaternion rotation)
    {
        if (_avaliblePool.Count == 0) return null;

        GameObject instance;

        int randPoolIndex = Random.Range(0, _avaliblePool.Count);

        instance = _avaliblePool[randPoolIndex];

        _avaliblePool.RemoveAt(randPoolIndex);

        instance.transform.SetPositionAndRotation(position, rotation);

        instance.SetActive(true);

        _activePool.Enqueue(instance);

        return instance;
    }

    public void RemoveObstacle(GameObject instance)
    {
        if (_activePool.Count == 0) return;

        _activePool.Dequeue();

        instance.SetActive(false);

        _avaliblePool.Add(instance);
    
    }

}
