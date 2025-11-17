using UnityEngine;

public class humanSpawner : MonoBehaviour
{
    public int numberOfSprites = 20;
    public Vector2 areaMin = new Vector2(-8f, -5f);
    public Vector2 areaMax = new Vector2(8f, 5);
    public GameObject spritePrefab; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnAllSprites();
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    void SpawnAllSprites()
    {
        for (int i = 0; i < numberOfSprites; i++)
        {
            Vector2 randomposition = new Vector2(Random.Range(areaMin.x, areaMax.x), Random.Range(areaMin.y, areaMax.y));
            Instantiate(spritePrefab, randomposition, Quaternion.identity);
        }
    }
}
