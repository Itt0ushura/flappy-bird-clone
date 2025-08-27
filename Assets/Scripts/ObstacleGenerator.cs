using UnityEngine;

public class ObstacleGenerator : UniversalGenerator
{
    [SerializeField] private ObstaclePooler _obstaclePooler;

    protected override void SpawnAt(float x)
    {
        var position = playerObject.transform.right * x;

        var obj = _obstaclePooler.GetObstacle(position, Quaternion.identity);

    }
    protected override void Cleaner(GameObject gameObject)
    {

        _obstaclePooler.RemoveObstacle(_obstaclePooler._activePool.Peek());

    }

    protected override bool HasOldest(out GameObject gameObject)
    {
        if (_obstaclePooler._activePool.Count > 0)
        {
            gameObject = _obstaclePooler._activePool.Peek();
            return true;
        }
        gameObject = null;
        return false;
    }
}


/*[SerializeField] private ObstaclePooler _obstaclePooler;

[SerializeField] private GameObject playerObject;

[SerializeField] private float _viewDistance;

[SerializeField] private float _cleanOffset;

[SerializeField] private float _spawnOffset;

private float nextSpawnX = 5f;

private void Update()
{
    SpawnLogic();

    DespawnLogic();
}


private void SpawnLogic()
{
    if (playerObject.transform.position.x + _viewDistance > nextSpawnX)
    {
        var obj = _obstaclePooler.GetObstacle(playerObject.transform.right * nextSpawnX, Quaternion.identity);
        nextSpawnX += _spawnOffset;

    }
}
private void DespawnLogic()
{
    if (_obstaclePooler._activePool.Count > 0 && _obstaclePooler._activePool.Peek().transform.position.x + _cleanOffset < playerObject.transform.position.x)
    {
        _obstaclePooler.RemoveObstacle(_obstaclePooler._activePool.Peek());
    }
}*/