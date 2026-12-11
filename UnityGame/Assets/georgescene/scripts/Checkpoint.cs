using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool activated = false;                 //each checkpoint only works once

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !other.CompareTag("Player")) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            player.PushCheckpoint(transform.position);      //push this spot onto the Stack
            activated = true;

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = Color.green;         //turns green so you can see it worked
        }
    }
}