using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("生成设置")]
    public GameObject enemyPrefab;        // 敌机预制体
    public float spawnRate = 2f;          // 生成间隔（秒）
    public float spawnRangeX = 7f;        // 生成范围X轴
    public float spawnY = 6f;             // 生成高度
    
    private float nextSpawnTime = 0f;
    
    void Update()
    {
        // 定时生成敌机
        if (Time.time >= nextSpawnTime && enemyPrefab != null)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnRate;
        }
    }
    
    void SpawnEnemy()
    {
        // 随机X位置
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0);
        
        // 生成敌机
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}