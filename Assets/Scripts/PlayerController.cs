using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float speed = 5f; // Speed of the player movement
    private Vector3 movement;
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        

    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxis("Horizontal");
        movement.z = Input.GetAxis("Vertical");

    }

    void Move()
    {
        //rb.AddForce(movement * speed * Time.deltaTime, ForceMode.Force);
        rb.MovePosition(rb.position + movement * speed * Time.deltaTime);


    }

    private void FixedUpdate()
    {
        Move();
    }
}

