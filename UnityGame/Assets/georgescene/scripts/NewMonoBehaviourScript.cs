using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    public Sprite[] walkFrames;                 //the walk sprites, filled in from the Inspector
    public float framesPerSecond = 8f;          //how fast the frames change
    private SpriteRenderer sr;                  //the component that shows the picture
    private float timer;                        //counts time since the last frame change
    private int currentFrame;                   //which frame is showing right now

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();    //finds the Sprite Renderer on this object
    }

    void Update()
    {
        if (walkFrames == null || walkFrames.Length == 0) return;   //nothing to show, so do nothing

        timer += Time.deltaTime;
        if (timer >= 1f / framesPerSecond)      //time to move to the next frame
        {
            timer = 0f;
            currentFrame = (currentFrame + 1) % walkFrames.Length;   //the % makes it loop back to frame 0
            sr.sprite = walkFrames[currentFrame];
        }
    }
}