using System.Collections;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject zombiePrefab;
    public int maxZombies = 10;
    public float spawnInterval = 5f;
    public float spawnRadius = 20f;
    
[Header("Spawn Around Player")]
    public bool spawnAroundPlayer = true;
    public Transform player;
    public float minDistanceFromPlayer = 10f;

 private int currentZombieCount = 0;

    void Start()
    {
 // Find player if not assigned
     if (player == null && spawnAroundPlayer)
        {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
      if (playerObj != null)
           player = playerObj.transform;
   }

 // Start spawning
        StartCoroutine(SpawnZombies());
    }

    IEnumerator SpawnZombies()
    {
        while (true)
      {
   // Check if we can spawn more zombies
            if (currentZombieCount < maxZombies)
     {
      SpawnZombie();
      }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnZombie()
    {
        Vector3 spawnPosition;

        if (spawnAroundPlayer && player != null)
 {
            // Spawn around player at random angle
     spawnPosition = GetRandomSpawnPositionAroundPlayer();
        }
        else
 {
       // Spawn around spawner position
     spawnPosition = GetRandomSpawnPosition();
        }

   // Instantiate zombie
        GameObject zombie = Instantiate(zombiePrefab, spawnPosition, Quaternion.identity);
        
        if (zombie != null)
        {
  currentZombieCount++;
    
 // Subscribe to zombie death (decrease count when zombie dies)
StartCoroutine(TrackZombie(zombie));
        }
    }

    IEnumerator TrackZombie(GameObject zombie)
    {
      // Wait until zombie is destroyed
        while (zombie != null)
        {
            yield return new WaitForSeconds(0.5f);
        }

        // Zombie died, decrease count
     currentZombieCount--;
    }

  Vector3 GetRandomSpawnPositionAroundPlayer()
    {
        Vector2 randomCircle = Random.insideUnitCircle.normalized;
    float randomDistance = Random.Range(minDistanceFromPlayer, spawnRadius);
        
        Vector3 spawnPos = player.position + new Vector3(
    randomCircle.x * randomDistance,
      0,
    randomCircle.y * randomDistance
        );

        return spawnPos;
    }

Vector3 GetRandomSpawnPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        
        Vector3 spawnPos = transform.position + new Vector3(
  randomCircle.x,
   0,
            randomCircle.y
        );

        return spawnPos;
    }

    // Draw spawn radius in editor
    void OnDrawGizmosSelected()
{
        Gizmos.color = Color.cyan;
        
  if (spawnAroundPlayer && player != null)
        {
      Gizmos.DrawWireSphere(player.position, spawnRadius);
       Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(player.position, minDistanceFromPlayer);
        }
        else
        {
            Gizmos.DrawWireSphere(transform.position, spawnRadius);
        }
    }
}
