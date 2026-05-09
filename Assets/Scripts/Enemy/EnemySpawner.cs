using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject[] enemyPrefabs;
    public int   maxEnemies    = 10;
    public float spawnRadius   = 30f;
    public float minSpawnDelay = 3f;
    public float maxSpawnDelay = 8f;

    int   _currentCount;
    float _spawnTimer;

    void Start()
    {
        _spawnTimer = Random.Range(minSpawnDelay, maxSpawnDelay);
    }

    void Update()
    {
        if (_currentCount >= maxEnemies) return;

        _spawnTimer -= Time.deltaTime;
        if (_spawnTimer <= 0f)
        {
            TrySpawn();
            _spawnTimer = Random.Range(minSpawnDelay, maxSpawnDelay);
        }
    }

    void TrySpawn()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        Vector3 randomPoint = transform.position + Random.insideUnitSphere * spawnRadius;
        randomPoint.y = transform.position.y;

        NavMeshHit hit;
        if (!NavMesh.SamplePosition(randomPoint, out hit, spawnRadius, NavMesh.AllAreas)) return;

        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        GameObject enemy = Instantiate(prefab, hit.position, Quaternion.Euler(0, Random.Range(0, 360f), 0));
        _currentCount++;

        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if (health != null)
            health.OnDied += () => _currentCount--;
    }
}
