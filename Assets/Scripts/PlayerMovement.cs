using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float Speed;

    float bounds = 7.4f;

    void Start()
    {

    }


    void Update()
    {
        float xinput = Input.GetAxisRaw("Horizontal");
        float newpositionx = transform.position.x + Speed * xinput * Time.deltaTime;
       
        if(newpositionx <=bounds && newpositionx >- bounds)
        {
            transform.position += new Vector3(Speed * xinput * Time.deltaTime, 0f, 0f);//Avanza hacia la derecha
        }
       
    }
}
