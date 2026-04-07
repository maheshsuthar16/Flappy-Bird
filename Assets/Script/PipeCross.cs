using UnityEngine;

public class PipeCross : MonoBehaviour
{   
    public  bool scored  = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

  private void OnTriggerEnter2D(Collider2D other)

    { if(scored ) return;

        if (other.CompareTag("Player"))
        {
            PlayerController.Instance.UpdateScore(5);
            scored = true;
        }
    }
}
