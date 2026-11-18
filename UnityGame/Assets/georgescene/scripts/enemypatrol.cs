using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 1.5f;              //how fast the enemy walks
    public float patrolDistance = 3f;       //how far it walks from its start point in each direction
    private float startX;                   //where the enemy began, the patrol is centered here
    private int direction = 1;              //1 = walking right, -1 = walking left

    void Start()
    {
        startX = transform.position.x;      //remembers the starting position
    }

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime, Space.World);   //walks in the current direction

        if (transform.position.x > startX + patrolDistance)      //reached the right edge, turn around
        {
            direction = -1;
        }
        else if (transform.position.x < startX - patrolDistance) //reached the left edge, turn around
        {
            direction = 1;
        }

        float size = Mathf.Abs(transform.localScale.x);          //keeps your chosen enemy size
        transform.localScale = new Vector3(direction * size, transform.localScale.y, 1);   //flips the sprite to face where it's walking
    }
}