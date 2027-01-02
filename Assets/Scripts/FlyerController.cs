using UnityEngine;

// Flies back and forth around its starting point while rising and dipping in a wave.
[RequireComponent(typeof(Rigidbody2D))]
public class FlyerController : MonoBehaviour
{
    [Header("Flight")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float range = 3f;
    [SerializeField] private float waveHeight = 0.6f;
    [SerializeField] private float waveSpeed = 3f;

    [Header("Stomp")]
    [SerializeField] private int points = 150;
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private AudioClip stompClip;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 home;
    private float offsetX;
    private float waveTime;
    private int direction = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        home = transform.position;
    }

    void FixedUpdate()
    {
        offsetX += direction * moveSpeed * Time.fixedDeltaTime;
        if (Mathf.Abs(offsetX) >= range)
        {
            offsetX = range * direction;
            direction *= -1;
            spriteRenderer.flipX = direction < 0;
        }

        waveTime += Time.fixedDeltaTime;
        float offsetY = Mathf.Sin(waveTime * waveSpeed) * waveHeight;

        rb.MovePosition(home + new Vector2(offsetX, offsetY));
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        // Feet above our middle: the player came down on top of us.
        if (collision.transform.position.y > transform.position.y + 0.6f)
        {
            Rigidbody2D playerBody = collision.rigidbody;
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, stompBounce);
            GameManager.Instance.AddScore(points);
            AudioManager.Instance.PlaySfx(stompClip);
            Destroy(gameObject);
        }
        else
        {
            GameManager.Instance.PlayerDied();
        }
    }

    void OnDrawGizmosSelected()
    {
        Vector2 center = Application.isPlaying ? home : (Vector2)transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(center, new Vector3(range * 2f, waveHeight * 2f, 0f));
    }
}
