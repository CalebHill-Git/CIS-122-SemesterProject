using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public int health = 3;                          //hits the enemy can take before dying

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(int amount)              //called by the sword when it hits
    {
        health -= amount;
        Debug.Log("Enemy hit! Health left: " + health);
        StartCoroutine(Flash());                    //quick red flash so you can see the hit

        if (health <= 0)
        {
            Debug.Log("Enemy defeated!");
            Destroy(gameObject);                    //remove the enemy from the game
        }
    }

    IEnumerator Flash()
    {
        if (sr == null) yield break;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        if (sr != null) sr.color = Color.white;
    }
}