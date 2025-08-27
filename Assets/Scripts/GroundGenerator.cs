using System.Collections.Generic;
using UnityEngine;

public class GroundGenerator : UniversalGenerator
{
    private Queue<GameObject> _visibleGroundList = new Queue<GameObject>();
    
    [SerializeField] private ObjectPooler _objectPooler;

    [SerializeField] private float _offsetZ;

    protected override void SpawnAt(float x)
    {
        var position = new Vector3(x, 0, _offsetZ);

        var gameObject = _objectPooler.GetObject(position, Quaternion.identity);

        _visibleGroundList.Enqueue(gameObject);
    }

    protected override void Cleaner(GameObject gameObject)
    {
        _visibleGroundList.Dequeue();

        _objectPooler.RemoveObject(gameObject);
    }

    protected override bool HasOldest(out GameObject gameObject)
    {
        if (_visibleGroundList.Count > 0)
        {
            gameObject = _visibleGroundList.Peek();
            return true;
        }
        gameObject = null;
        return false;
    }
}


/*private Queue<GameObject> _visibleGroundList = new Queue<GameObject>();

[SerializeField] private GameObject playerObject;

[SerializeField] private ObjectPooler _objectPooler;

[SerializeField] private float _viewDistance;

[SerializeField] private float _cleanOffset;

[SerializeField] private float _spawnOffset;

[SerializeField] private float _offsetZ;

private float nextSpawnX = 0f;


void Update()
{

    SpawnLogic();

    DespawnLogic();

}

private void SpawnLogic()
{
    if (playerObject.transform.position.x + _viewDistance > nextSpawnX)
    {
        var obj = _objectPooler.GetObject(playerObject.transform.right * nextSpawnX + new Vector3(0, 0, _offsetZ), Quaternion.identity);
        _visibleGroundList.Enqueue(obj);
        nextSpawnX += _spawnOffset;

    }
}
private void DespawnLogic()
{
    if (_visibleGroundList.Count > 0 && _visibleGroundList.Peek().transform.position.x + _cleanOffset < playerObject.transform.position.x)
    {
        var o = _visibleGroundList.Dequeue();
        _objectPooler.RemoveObject(o);
    }
}*/