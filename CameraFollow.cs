using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 3.5f, -6f);
    public float smoothTime = 0.12f;
    public float lookAheadFactor = 1.5f;

    Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 forwardVel = target.GetComponent<Rigidbody>()?.velocity ?? Vector3.zero;
        Vector3 lookAhead = target.forward * forwardVel.magnitude * 0.02f * lookAheadFactor;

        Vector3 desiredPos = target.position + target.TransformDirection(offset) + lookAhead;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothTime);

        // optional: dynamic look
        transform.LookAt(target.position + Vector3.up * 1.5f + forwardVel * 0.02f);
    }
}