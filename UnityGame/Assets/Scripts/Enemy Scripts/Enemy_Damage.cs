//written by Chase Pangburn
using UnityEngine;

public class Enemy_Damage : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    public CHealth health;

    [Header("Death FX")]
    [SerializeField] private GameObject[] deathParts;
    [SerializeField] private float spawnForce = 5f;
    [SerializeField] private float torque = 5f;
    [SerializeField] private float lifetime = 2f;



    private void OnEnable()
    {
        health.OnDamaged += HandleDamage;
        health.OnDeath += HandleDeath;
    }


    private void OnDisable()
    {
        health.OnDamaged -= HandleDamage;
        health.OnDeath -= HandleDeath;
    }


    void HandleDamage(Vector2 sourcePoint)
    {
        int knockbackDir = 0;
        knockbackDir = transform.position.x > sourcePoint.x ? 1 : -1;

        enemy.StateMachine.ChangeState(new DamagedState(enemy, knockbackDir));
    }


    void HandleDeath(Vector2 sourcePosition)
    {
        if (deathParts.Length == 0)
        {
            if (enemy.Anim.HasState(0, Animator.StringToHash("Base Layer.Death")))
            {
                enemy.Anim.Play("Base Layer.Death", 0);
                Destroy(gameObject, 1f);
            }
            else
            {
                Destroy(gameObject);
            }

            return;
        }

        foreach (GameObject prefab in deathParts)
        {
            Quaternion rotation = Quaternion.Euler(0, 0, Random.Range(0.5f, 1f)).normalized;
            GameObject part = Instantiate(prefab, transform.position, rotation);

            Rigidbody2D rb = part.GetComponent<Rigidbody2D>();

            Vector2 randomDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(0.5f, 1f)).normalized;
            rb.linearVelocity = randomDirection * spawnForce;
            rb.AddTorque(Random.Range(-torque,torque), ForceMode2D.Impulse);
            
            Destroy(part, lifetime);
        }

        Destroy(gameObject);
    }

}
