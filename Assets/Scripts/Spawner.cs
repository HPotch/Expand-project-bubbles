// Spawns
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private BoxCollider2D range;
    [SerializeField] private GameObject bubblePrefab;
    [SerializeField] private float spawnRate = 1f;
    
    private float _spawnTimer = 0f;
    private void Update()
    {
        _spawnTimer += Time.deltaTime;
        if (_spawnTimer >= spawnRate)
        {
            SpawnBubble();
            _spawnTimer = 0f;
        }
    }

    private void SpawnBubble()
    {
        GameObject bubble = Instantiate(bubblePrefab, transform);
        bubble.transform.position = new Vector3(
            Random.Range(range.offset.x - range.size.x / 2f, range.offset.x + range.size.x  / 2f),
            Random.Range(range.offset.y - range.size.y  / 2f, range.offset.y + range.size.y  / 2f),
            0f
        );
    }
}
