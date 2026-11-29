using UnityEngine;

public class FollowPlane : MonoBehaviour
{
    private GameObject _plane;
    private Vector3 offset = new Vector3(50, 20, 70); //sets the camera's offset to ensure its always the same distance from the plane
    void Start()
    {
        _plane = GameObject.Find("Plane");
    }
    void LateUpdate() //ensures the plane doesnt look jittery from the camera's point of view
    {
        transform.position = _plane.transform.position + offset; //assigns the camera to follow the plane
    }
}
