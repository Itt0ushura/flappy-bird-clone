using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    [SerializeField] private GameObject _playerGameObject;

    [SerializeField] private TextMeshProUGUI _metersCounter;

    private Vector2 _startPos;

    private Vector2 _currentPos;

    void Start()
    {
        _startPos = _playerGameObject.transform.position;
    }

    void LateUpdate()
    {
        MetersCounter(_playerGameObject);
    }

    public void MetersCounter(GameObject player)
    {
        _currentPos = player.transform.position;

        float Distance = Mathf.Round(Vector2.Distance(_startPos, _currentPos));

        _metersCounter.text = Distance + " m";
    }
}
