using UnityEngine;
using UnityEngine.WSA;

public class BallMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] Vector2 LaunchForce;
    bool isBallLaunched = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
      
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Launch") && !isBallLaunched) 
        {
            isBallLaunched = true;
            rb.AddForce(LaunchForce);
            transform.parent = null;
        }
     
    }
}
