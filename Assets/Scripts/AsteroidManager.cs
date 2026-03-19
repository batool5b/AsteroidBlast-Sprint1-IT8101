using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class AsteroidManager : MonoBehaviour
{
    [SerializeField] private int startingAsteroids;
    [SerializeField] private int maxAsteroids; 
    [SerializeField] private List<GameObject> asteroidPrefabs;
    [SerializeField] private int[] numToSpawnOnDeath; 
    [SerializeField] private Rect spawnArea;

    private int currentAsteroidCount;


    private void Start()
    {
        float height = Camera.main.orthographicSize * 2f;
        float width = height * Camera.main.aspect;

        spawnArea = new Rect(
            Camera.main.transform.position.x - width / 2,
            Camera.main.transform.position.y - height / 2,
            width,
            height
        );

        StartCoroutine(SpawnInititialAsteroid());
    }

    private IEnumerator SpawnInititialAsteroid()
    {
        for (int i = 0; i < startingAsteroids; i++)
        {
            yield return new WaitForSeconds(0.1f);
            SpawnRandomAsteroid(3, GetSpawnPointRandom());
        }
        StartCoroutine(AsteroidSpawner());
    }

    private IEnumerator AsteroidSpawner()
    {
        while (currentAsteroidCount >= maxAsteroids)
        {
            yield return new WaitForEndOfFrame();
        }
        yield return new WaitForSeconds(0.1f);
        SpawnRandomAsteroid(3, GetSpawnPointRandom());
        StartCoroutine(AsteroidSpawner());
    }

    private Vector2 GetSpawnPointRandom() 
    {
        Vector2 spawnPosition = new Vector2(
            Random.Range(spawnArea.xMin, spawnArea.xMax),
            Random.Range(spawnArea.yMin, spawnArea.yMax)
         );
        return spawnPosition;
    }

    private void SpawnRandomAsteroid(int size, Vector2 spawnPosition)
    {
        IEnumerable<GameObject> SizePrefabs = asteroidPrefabs.Where((prefab) => prefab.GetComponent<AsteroidController>().Size == size);
        if (SizePrefabs == null || SizePrefabs.Count() == 0)
        {
            Debug.LogError($"No asteroid prefabs found for size {size}");
            return;
        }
        int index = Random.Range(0, SizePrefabs.Count());
        GameObject asteroidContainer = Instantiate(SizePrefabs.ElementAt(index), transform);
        asteroidContainer.transform.position = spawnPosition;

        AsteroidController controller = asteroidContainer.GetComponent<AsteroidController>();
        controller.OnAsteroidDid += OnAsteroidDid;

        if (size == 3)
        {
            currentAsteroidCount++;
        }
    }

    private void OnAsteroidDid(AsteroidController asteroid)
    {
        int size = asteroid.Size;
        Destroy(asteroid.gameObject);

        GameEvent.Instance.AddToScore(1);

        if (size == 3)
        {
            currentAsteroidCount--;
        }
        Vector2 asteroidPoint = asteroid.transform.position;

        size--;
        int numToSpawn = numToSpawnOnDeath[size];
        if (size > 0)
        {
            for (int i = 0; i < numToSpawn; i++)
            {
                SpawnRandomAsteroid(size, (Random.insideUnitCircle * 5f) + asteroidPoint);
            }
        }
    }
}
