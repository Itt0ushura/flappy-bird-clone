using UnityEngine;

public abstract class UniversalGenerator : MonoBehaviour
{

    [SerializeField] protected Transform playerObject;

    [SerializeField] protected float _viewDistance;

    [SerializeField] protected float _cleanOffset;

    [SerializeField] protected float _spawnOffset;

    protected float nextSpawnX;


    private void Update()
    {

        SpawnLoop();
        CleanupLoop();

    }

    private void SpawnLoop()
    {
        while (playerObject.position.x + _viewDistance > nextSpawnX)
        {
            SpawnAt(nextSpawnX);

            nextSpawnX += _spawnOffset;

        }
    }
    private void CleanupLoop()
    {
        while (HasOldest(out var go) && go.transform.position.x + _cleanOffset < playerObject.position.x)
        {
            Cleaner(go);
        }
    }

    protected abstract void SpawnAt(float x);
    protected abstract bool HasOldest(out GameObject gameObject);
    protected abstract void Cleaner(GameObject gameObject);
}
