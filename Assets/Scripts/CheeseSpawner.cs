using UnityEngine;

public class CheeseSpawner: MonoBehaviour
{
    public GameObject   cheesePrefab;
     public int MaxCheese = 15;
    public  float Spawninterval = 1.25f;
    public Vector2 minBounds;
     public Vector2 maxBounds;


    void Start()
    {
         InvokeRepeating(nameof(SpawnCheese), 0f, Spawninterval);
    }
    void SpawnCheese()
    {
         if (GameObject.FindGameObjectsWithTag("Cheese").Length >= MaxCheese)
            return;

          Vector2 randomPosition = new Vector2(Random.Range(minBounds.x, maxBounds.x), Random.Range(minBounds.y, maxBounds.y));
         Instantiate(cheesePrefab, randomPosition, Quaternion.identity);
    }
}