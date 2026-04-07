using UnityEngine;

public class MovingLeft : MonoBehaviour
{   public  float leftSpeed = 2.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.left * leftSpeed *Time.deltaTime);

        if(transform.position.x <-3)
            Destroy(gameObject);
        }
    }
