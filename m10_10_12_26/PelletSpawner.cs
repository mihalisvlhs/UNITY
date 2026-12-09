using UnityEngine;
public class PelletSpawner : MonoBehaviour
{
public GameObject pelletPrefab;
public float spawnInterval = 0.8f;
public float xRange = 7.5f;
void Start()
{
InvokeRepeating(nameof(SpawnPellet), 0.5f, spawnInterval);
}
void SpawnPellet()
{
float randomX = Random.Range(-xRange, xRange);
Vector3 spawnPos = new Vector3(randomX, transform.position.y, 0f);
Instantiate(pelletPrefab, spawnPos, Quaternion.identity);
}
}