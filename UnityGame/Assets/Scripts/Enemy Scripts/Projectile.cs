//written by Chase Pangburn
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask targetLayer;

    public float Lifetime { get; set; } = 5f;
    public int Damage { get; set; } = 1;


    void Start()
    {
        Destroy(gameObject, Lifetime);
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Bitwise Opperator
        if(((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            Destroy(gameObject);
            return;
        }

        if(((1 << collision.gameObject.layer) & targetLayer) == 0)
        {
            return;
        }

        CHealth health = collision.GetComponentInChildren<CHealth>();

        if (health)
        {
            health.ChangeHealth(-Damage, transform.position);
            Destroy(gameObject);
        }
    }
}
