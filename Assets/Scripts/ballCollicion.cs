using UnityEngine;

public class ballCollicion : MonoBehaviour
    
{
    GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

     void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Block"))
        {
            Destroy(collision.gameObject);
            gameManager.DecreaseBlock();
        }
       
    }

     void OnTriggerEnter2D(Collider2D collision)
    {
        gameManager.GameOver();
    }

}
