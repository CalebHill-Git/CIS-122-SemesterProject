using UnityEngine;

public class Magic : MonoBehaviour   // made by Caleb Hill
{
    public PlayerMovement player;

    [Header("Teleport Variables")]
    public float spellRange;
    public float spellCooldown;
    public LayerMask obstacleLayer;

    public float playerRadius = 1.5f;            //variables needed for different spells

    [Header("GravWell Variables")]
    public GameObject gravWellPrefab;
    public int damage;
    public float damageRadius = 5;
    public LayerMask emenyLayer;

    public bool CanCast => Time.time >= nextCastTime;
    public float nextCastTime;


    public void MagicAnimationFinished()
    {
        player.AnimationFinished();
        CastSpell();
    }

    private void CastSpell()                
    {
        //Teleport();
        GravWell();
    }


    private void Teleport()
    {
        if (!CanCast)
        {
            return;
        }

        Vector2 direction = new Vector2(player.facingDirection, 0);
        Vector2 targetpostioion = (Vector2)player.transform.position + direction * spellRange;  //chooses a spot to teleport you to in the direction youre facing

        Collider2D hit = Physics2D.OverlapCircle(targetpostioion, playerRadius, obstacleLayer);

        if(hit != null)
        {
            float step = .1f;
            Vector2 adjustedPosition = targetpostioion;             //adjusts the target position so you dont teleport into a wall

            while(hit!=null && Vector2.Distance(adjustedPosition, player.transform.position) > 0)
            {
                adjustedPosition -= direction * step;
                hit = Physics2D.OverlapCircle(adjustedPosition, playerRadius, obstacleLayer);
            }
            targetpostioion = adjustedPosition;
        }

        player.transform.position = targetpostioion;            //actaully does the teleport
        nextCastTime = Time.time + spellCooldown;
    }

    private void GravWell()
    {
        if (!CanCast)
        {
            return;
        }
        Collider2D[] enemies = Physics2D.OverlapCircleAll(player.transform.position, damageRadius, emenyLayer); // finds all the enemies in range

        foreach(Collider2D enemy in enemies)
        {
            CHealth health = enemy.GetComponent<CHealth>();
            if(health != null)
            {
                health.ChangeHealth(-damage,player.transform.position);  //deals damage and calculates knockback
            }
            if(gravWellPrefab != null)
            {
                GameObject newFX = Instantiate(gravWellPrefab, enemy.transform.position, Quaternion.identity);
                Destroy(newFX, 2);          //calls the animation on the enemies
            }
        }
        nextCastTime = Time.time + spellCooldown;
    }

}
