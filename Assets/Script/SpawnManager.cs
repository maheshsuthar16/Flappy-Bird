using UnityEngine;

public class SpawnManager : MonoBehaviour
{   
    public GameObject prefabspipe;
    public float startDelay= 1.0f;
    public float spawnInterwal = 1.5f;
    public float lowerBound = -5.50f;
    public float TopBound = -0.85f;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnPosition", startDelay, spawnInterwal);
        
    }

    // Update is called once per  
    void Update()
    {
    }
    void SpawnPosition()
    {
               Vector2 spawnPosition = new Vector2( 3,Random.Range(lowerBound , TopBound));

               Instantiate(prefabspipe, spawnPosition , prefabspipe.transform.rotation);

    }



    public void increaseTheDifficulty()
    {
        spawnInterwal = Mathf.Max(0.7f ,spawnInterwal- 0.1f);
    }

    
    
    
}
