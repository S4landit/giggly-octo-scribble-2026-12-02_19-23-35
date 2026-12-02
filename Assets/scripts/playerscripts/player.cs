using UnityEngine;

public class player : MonoBehaviour
{

    public float speed = 5f;
    private Rigidbody2D rb;

    public float jumppower = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveinput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveinput * speed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space)) {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumppower);
        }
    }
}
// * Time.deltaTime, 