using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class player : MonoBehaviour
{

    public float speed = 5f;
    private Rigidbody2D rb;
    [SerializeField] private BoxCollider2D collider;
    [SerializeField] private int jumps = 2;
    private int defaultjumps = 2;
    public float jumppower = 3;

    [SerializeField] private GameObject loseUI;
    [SerializeField] private TextMeshProUGUI hptxt;
    [SerializeField] private int maxhp = 100;
    [SerializeField] private int hp = 10;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        hp = maxhp;
        hptxt.text = hp.ToString() + " hp";
    }
    void Update()
    {
        float moveinput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveinput * speed, rb.linearVelocity.y);


        if (Input.GetKeyDown(KeyCode.Space) && jumps > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumppower);
            jumps--;
        }

        if(hp <= 0 || transform.position.y < -6) {
            Destroy(gameObject);
            Destroy(hptxt);
            loseUI.SetActive(true);
        }
    }
    void OnCollisionEnter2D(Collision2D collider)
    {
        if (collider.gameObject.CompareTag("Ground"))
        {
            jumps = defaultjumps;
            //speed = 5.5f;
        }
        if (collider.gameObject.CompareTag("Damage")) {
            hp -= 25;
            hptxt.text = hp.ToString() + " hp";
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumppower);
            StartCoroutine(BlinkRed());
        }
    }

    private IEnumerator BlinkRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }
}
