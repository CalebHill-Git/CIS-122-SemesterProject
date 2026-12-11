using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;                              //drag the Player in here from the Hierarchy
    public Vector3 offset = new Vector3(0, 1, -10);       //keep z at -10 or the camera won't see anything

    void LateUpdate()                                     //runs after the player moves so the camera doesn't jitter
    {
        transform.position = target.position + offset;    //copies only the player's position, not flip or tilt
    }
}