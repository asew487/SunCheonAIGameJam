using UnityEngine;

public class FollowVector : MonoBehaviour
{
    public Transform target;
    Vector3 offset;
    public bool followX = true;
    public bool followY = true;
    public bool followZ = true;

    private void Awake()
    {
        offset = transform.position - target.position;
    }

    void Update()
    {
        if (!followX) offset.x = transform.position.x - target.position.x;
        if (!followY) offset.y = transform.position.y - target.position.y;
        if (!followZ) offset.z = transform.position.z - target.position.z;
        transform.position = target.position + offset;
    }
}
