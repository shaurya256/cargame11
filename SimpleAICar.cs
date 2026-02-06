using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleAICar : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 20f;
    public float steerSpeed = 2f;
    public float reachDistance = 5f;

    int currentWP = 0;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (waypoints == null || waypoints.Length == 0)
            Debug.LogWarning("AI needs waypoints assigned.");
    }

    void FixedUpdate()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[currentWP];
        Vector3 dir = (target.position - transform.position).normalized;
        Quaternion lookRot = Quaternion.LookRotation(dir, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, steerSpeed * Time.fixedDeltaTime);

        Vector3 desiredVel = transform.forward * speed;
        rb.velocity = Vector3.Lerp(rb.velocity, desiredVel, 0.02f);

        if (Vector3.Distance(transform.position, target.position) < reachDistance)
            currentWP = (currentWP + 1) % waypoints.Length;
    }
}