using UnityEngine;

// Hangs in the air, gets angry when the player comes near, slams down, then climbs back.
[RequireComponent(typeof(Rigidbody2D))]
public class SlammerController : MonoBehaviour
{
    private enum State { Waiting, Warning, Falling, Resting, Rising }

    [Header("Trigger")]
    [SerializeField] private float triggerDistance = 1.5f;
    [SerializeField] private float warningTime = 0.35f;
    [SerializeField] private float shakeWidth = 0.06f;

    [Header("Movement")]
    [SerializeField] private float fallSpeed = 14f;
    [SerializeField] private float restTime = 0.8f;
    [SerializeField] private float riseSpeed = 2.5f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Audio")]
    [SerializeField] private AudioClip slamClip;

    private static readonly int AngryHash = Animator.StringToHash("Angry");

    private Rigidbody2D rb;
    private Animator animator;
    private Transform player;
    private State state = State.Waiting;
    private float timer;
    private float homeX;
    private float topY;
    private float floorY;

    // The sprite is drawn 3 pixels above its pivot.
    private const float SpriteGap = 3f / 18f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        homeX = transform.position.x;
        topY = transform.position.y;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 20f, groundLayer);
        floorY = hit.collider != null ? hit.point.y - SpriteGap : topY;
    }

    void FixedUpdate()
    {
        switch (state)
        {
            case State.Waiting:
                bool near = Mathf.Abs(player.position.x - transform.position.x) < triggerDistance;
                if (near && player.position.y < transform.position.y) Enter(State.Warning, warningTime);
                break;

            case State.Warning:
                // Trembling tells the player what is coming.
                float shake = Mathf.Sin(timer * 90f) * shakeWidth;
                rb.MovePosition(new Vector2(homeX + shake, topY));
                if (TimerDone()) Enter(State.Falling, 0f);
                break;

            case State.Falling:
                if (MoveTowards(floorY, fallSpeed))
                {
                    AudioManager.Instance.PlaySfx(slamClip);
                    Enter(State.Resting, restTime);
                }
                break;

            case State.Resting:
                if (TimerDone()) Enter(State.Rising, 0f);
                break;

            case State.Rising:
                if (MoveTowards(topY, riseSpeed)) Enter(State.Waiting, 0f);
                break;
        }
    }

    private void Enter(State next, float duration)
    {
        state = next;
        timer = duration;
        animator.SetBool(AngryHash, state == State.Warning || state == State.Falling);
    }

    private bool TimerDone()
    {
        timer -= Time.fixedDeltaTime;
        return timer <= 0f;
    }

    private bool MoveTowards(float targetY, float speed)
    {
        float y = Mathf.MoveTowards(rb.position.y, targetY, speed * Time.fixedDeltaTime);
        rb.MovePosition(new Vector2(homeX, y));
        return Mathf.Approximately(y, targetY);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        // Standing on its head is safe; its sides and its underside are not.
        if (collision.transform.position.y < transform.position.y + 0.8f)
        {
            GameManager.Instance.PlayerDied();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position + Vector3.left * triggerDistance,
                        transform.position + Vector3.right * triggerDistance);
    }
}
