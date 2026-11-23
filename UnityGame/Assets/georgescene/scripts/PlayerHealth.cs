using UnityEngine;
using System.Collections.Generic;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;                       //hearts the player starts with
    public float invincibleTime = 1f;               //seconds of safety after getting hit

    private int health;
    private float invincibleUntil;                  //time when we can be hit again
    private Rigidbody2D rb;

    //Stack of respawn points: the last one pushed is the first one used (last in, first out)
    private Stack<Vector3> checkpoints = new Stack<Vector3>();

    void Start()
    {
        health = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        checkpoints.Push(transform.position);       //the level start is the first checkpoint
    }

    public void PushCheckpoint(Vector3 position)    //called by a Checkpoint when you touch it
    {
        checkpoints.Push(position + Vector3.up * 0.5f);     //a little above the ground so we don't spawn inside it
        Debug.Log("Checkpoint saved! Checkpoints in stack: " + checkpoints.Count);
    }

    public void TakeDamage(int amount)
    {
        if (Time.time < invincibleUntil) return;    //still safe from the last hit
        invincibleUntil = Time.time + invincibleTime;

        health -= amount;
        Debug.Log("Player hit! Health: " + health);

        if (health <= 0)
        {
            Respawn();
        }
    }

    void Respawn()
    {
        Debug.Log("Player died. Respawning at the latest checkpoint...");
        health = maxHealth;
        transform.position = checkpoints.Peek();    //Peek = look at the top of the stack without removing it
        rb.linearVelocity = Vector2.zero;           //stop any falling or moving
    }

    void OnGUI()                                    //draws the health + checkpoint text on the screen
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 28;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(250, 18, 500, 35), "Checkpoints saved: " + (checkpoints.Count - 1), style);
        style.fontSize = 20;
        style.normal.textColor = Color.yellow;
        GUI.Label(new Rect(15, 100, 500, 35), "Checkpoints saved: " + (checkpoints.Count - 1), style);
    }
}