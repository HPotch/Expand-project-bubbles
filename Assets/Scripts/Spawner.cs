// Spawns
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private BoxCollider2D range;
    [SerializeField] private GameObject bubblePrefab;
    [SerializeField] private Vector2Int startAmount = new Vector2Int(5, 8);
    [SerializeField] private Vector2 spawnRate = new Vector2(3f, 15f);
    [SerializeField] private Vector2Int burstSize = new Vector2Int(2, 6);
    [SerializeField] private float timeScale = 1f;

    private float _currentSpawnRate;
    
    private float _spawnTimer = 0f;
    
    
    private void Awake()
    {
        _currentSpawnRate = Random.Range(spawnRate.x, spawnRate.y);
        for (int i = 0; i < Random.Range(startAmount.x, startAmount.y); i++)
                SpawnBubble();
    }

    private void Update()
    {
        timeScale = Mathf.Max(GameManager.Instance.sentiment * 2f, 0.3f);

        _spawnTimer += Time.deltaTime * timeScale;
        if (_spawnTimer >= _currentSpawnRate)
        {
            for (int i = 0; i < Random.Range(burstSize.x, burstSize.y); i++)
                SpawnBubble();
                
            _spawnTimer = 0f;
            _currentSpawnRate = Random.Range(spawnRate.x, spawnRate.y);
        }
    }

    private void SpawnBubble()
    {
        GameObject bubble = Instantiate(bubblePrefab, transform);
        bubble.transform.position = new Vector3(
            Random.Range(range.offset.x - range.size.x / 2f, range.offset.x + range.size.x  / 2f),
            Random.Range(range.offset.y - range.size.y  / 2f, range.offset.y + range.size.y  / 2f),
            0f);
    }
}
