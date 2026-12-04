using UnityEngine;
using System.Collections;

public class EnemyAttack : MonoBehaviour
{
    public GameObject weapon;               //the EnemyWeapon child (drag it in)
    public float attackRange = 2f;          //how close the player must be (sideways)
    public float windupTime = 0.4f;         //yellow warning time before the swing
    public float swingTime = 0.25f;         //how long the weapon is out
    public float cooldown = 1.5f;           //wait time before the next attack

    private Transform player;
    private EnemyPatrolWerk patrol;
    private SpriteRenderer sr;
    private bool attacking = false;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");   //find the player by its tag
        if (p != null) player = p.transform;
        patrol = GetComponent<EnemyPatrolWerk>();
        sr = GetComponent<SpriteRenderer>();
        if (weapon != null) weapon.SetActive(false);                 //weapon is hidden until the swing
    }

    void Update()
    {
        if (attacking || player == null) return;

        float dx = Mathf.Abs(player.position.x - transform.position.x);
        float dy = Mathf.Abs(player.position.y - transform.position.y);

        if (dx <= attackRange && dy < 1.5f)         //player is close and on about the same level
        {
            StartCoroutine(Attack());
        }
    }

    IEnumerator Attack()
    {
        attacking = true;
        patrol.isPaused = true;                                                   //stop walking
        patrol.direction = player.position.x > transform.position.x ? 1 : -1;     //face the player

        if (sr != null) sr.color = Color.yellow;                                  //warning flash
        yield return new WaitForSeconds(windupTime);
        if (sr != null) sr.color = Color.white;

        if (weapon != null) weapon.SetActive(true);                               //swing!
        yield return new WaitForSeconds(swingTime);
        if (weapon != null) weapon.SetActive(false);

        patrol.isPaused = false;                                                  //back to patrolling
        yield return new WaitForSeconds(cooldown);
        attacking = false;
    }
}