using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    public Sprite[] walkFrames;                 //the walk pictures, in order (walk-1 to walk-6)
    public float framesPerSecond = 8f;          //how fast the walk cycle plays

    private SpriteRenderer sr;                  //the thing that shows the picture
    private float timer;                        //counts time until the next frame
    private int frame;                          //which frame we are on right now

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (walkFrames == null || walkFrames.Length == 0) return;    //nothing to show yet

        timer += Time.deltaTime;
        if (timer >= 1f / framesPerSecond)                           //time to switch pictures
        {
            timer -= 1f / framesPerSecond;
            frame = (frame + 1) % walkFrames.Length;                 //next frame, loop back to the start after the last one
            sr.sprite = walkFrames[frame];
        }
    }
}