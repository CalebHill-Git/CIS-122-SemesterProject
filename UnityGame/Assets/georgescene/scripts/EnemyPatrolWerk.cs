using UnityEngine;

public class EnemyPatrolWerk : MonoBehaviour
{
    public float speed = 1.5f;              //how fast the enemy walks
    public float patrolDistance = 3f;       //how far it walks from where it started before turning around
    public bool isPaused = false;           //EnemyAttack turns this on while the enemy is attacking
    public int direction = 1;               //1 = right, -1 = left

    private Rigidbody2D rb;
    private float startX;                   //where the enemy started
    private float baseScaleX;               //remembers the size you set so flipping does not resize it

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startX = transform.position.x;
        baseScaleX = Mathf.Abs(transform.localScale.x);
    }

    void FixedUpdate()
    {
        if (!isPaused)
        {
            //turn around when we have walked too far from the start point
            if (transform.position.x > startX + patrolDistance) direction = -1;
            else if (transform.position.x < startX - patrolDistance) direction = 1;

            rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);    //stand still while attacking
        }

        //flip the sprite (and its weapon child) to face the way we are going
        Vector3 s = transform.localScale;
        s.x = baseScaleX * direction;
        transform.localScale = s;
    }
}