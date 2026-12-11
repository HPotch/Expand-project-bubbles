using UnityEngine;
using System.Collections;


public class Spawner : MonoBehaviour
{
    [SerializeField] private BoxCollider2D range;
    [SerializeField] private GameObject bubblePrefab;
    [SerializeField] private Vector2Int startAmount = new Vector2Int(5, 8);
    [SerializeField] private Vector2 spawnRate = new Vector2(3f, 15f);
    [SerializeField] private Vector2Int burstSize = new Vector2Int(2, 6);
    [SerializeField] private float timeScale = 1f;
    [SerializeField] private float burstTime = 0.05f;

    private float _currentSpawnRate;
    
    private float _spawnTimer = 0f;
    
    
    private void Awake()
    {
        _currentSpawnRate = Random.Range(spawnRate.x, spawnRate.y);
        StartCoroutine(BurstRoutine(Random.Range(startAmount.x, startAmount.y)));
    }

    private void Update()
    {
        timeScale = Mathf.Max(GameManager.Instance.sentiment * 2f, 0.3f);

        _spawnTimer += Time.deltaTime * timeScale * GameManager.Instance.timeMultiplier;
        if (_spawnTimer >= _currentSpawnRate)
        {
            StartCoroutine(BurstRoutine(Random.Range(burstSize.x, burstSize.y)));
                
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

    private IEnumerator BurstRoutine(int amount)
    {
        float timeMultiplier = GameManager.Instance ? GameManager.Instance.timeMultiplier : 1f;
        for (int i = 0; i < amount; i++)
        {
            yield return new WaitForSeconds(burstTime * timeMultiplier);
            SpawnBubble();
        }
    }
}
