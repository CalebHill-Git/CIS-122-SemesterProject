using UnityEngine;

public class Magic : MonoBehaviour
{
    public PlayerMovement player;
    public float spellRange;
    public float spellCooldown;
    public LayerMask obstacleLayer;

    public float playerRadius = 1.5f;
    public bool CanCast => Time.time >= nextCastTime;
    public float nextCastTime;


    public void MagicAnimationFinished()
    {
        player.AnimationFinished();
        CastSpell();
    }

    private void CastSpell()
    {
        Teleport();
    }


    private void Teleport()
    {
        Vector2 direction = new Vector2(player.facingDirection, 0);
        Vector2 targetpostioion = (Vector2)player.transform.position + direction * spellRange;

        Collider2D hit = Physics2D.OverlapCircle(targetpostioion, playerRadius, obstacleLayer);

        if(hit != null)
        {
            float step = .1f;
            Vector2 adjustedPosition = targetpostioion;

            while(hit!=null && Vector2.Distance(adjustedPosition, player.transform.position) > 0)
            {
                adjustedPosition -= direction * step;
                hit = Physics2D.OverlapCircle(adjustedPosition, playerRadius, obstacleLayer);
            }
            targetpostioion = adjustedPosition;
        }

        player.transform.position = targetpostioion;
        nextCastTime = Time.time + spellCooldown;
    }

}
