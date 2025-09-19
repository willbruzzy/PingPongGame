using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    public float speed = 8f;
    public float speedIncrementOnHit = 0.5f;
    public AudioSource audioSource;
    public AudioClip hitPaddleSfx;
    public AudioClip hitWallSfx;
    public AudioClip scoreSfx;

    Rigidbody2D rb;
    Vector3 startPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;
    }

    public void LaunchRandom()
    {
        int dirX = Random.value < 0.5f ? -1 : 1;
        ResetAndServe(dirX);
    }

    public void ResetAndServe(int dirX)
    {
        transform.position = startPos;
        rb.linearVelocity = Vector2.zero;
        Vector2 dir = new Vector2(dirX, Random.Range(-0.6f, 0.6f)).normalized;
        rb.linearVelocity = dir * speed;
        Play(scoreSfx);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // Light “english”: add a bit of Y depending on contact point
        if (col.collider.CompareTag("Paddle"))
        {
            float y = HitFactor(transform.position, col.transform.position, col.collider.bounds.size.y);
            Vector2 dir = new Vector2(Mathf.Sign(rb.linearVelocity.x), y).normalized;
            rb.linearVelocity = dir * (rb.linearVelocity.magnitude + speedIncrementOnHit);
            Play(hitPaddleSfx);
        }
        else if (col.collider.CompareTag("Wall"))
        {
            Play(hitWallSfx);
        }
    }

    float HitFactor(Vector2 ballPos, Vector2 paddlePos, float paddleHeight)
    {
        return (ballPos.y - paddlePos.y) / paddleHeight * 2f; // -1..1 range-ish
    }

    void Play(AudioClip clip)
    {
        if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
    }
}