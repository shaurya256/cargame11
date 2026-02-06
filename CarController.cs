using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public WheelCollider[] wheelColliders;    // FL, FR, RL, RR
    public Transform[] wheelMeshes;           // visual wheels in same order
    public float maxSteerAngle = 30f;
    public float motorTorque = 400f;
    public float brakeTorque = 800f;
    public float downforce = 100f;
    public float maxSpeed = 60f; // m/s

    Rigidbody rb;

    float handbrakeInput;
    float motorInput;
    float steerInput;
    float currentBrake;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.5f, 0.2f); // tune for stability
    }

    void Update()
    {
        // Basic input (replace with your input system)
        steerInput = Input.GetAxis("Horizontal");
        motorInput = Input.GetAxis("Vertical");
        handbrakeInput = Input.GetKey(KeyCode.Space) ? 1f : 0f;

        UpdateWheelVisuals();
    }

    void FixedUpdate()
    {
        ApplySteering();
        ApplyMotorAndBrakes();
        ApplyDownforce();
        LimitSpeed();
    }

    void ApplySteering()
    {
        float steerAngle = maxSteerAngle * steerInput;
        wheelColliders[0].steerAngle = steerAngle;
        wheelColliders[1].steerAngle = steerAngle;
    }

    void ApplyMotorAndBrakes()
    {
        float currentSpeed = rb.velocity.magnitude;
        float torque = motorTorque * motorInput;
        if (currentSpeed > maxSpeed && motorInput > 0) torque = 0f;

        // apply motor to rear wheels (index 2,3)
        wheelColliders[2].motorTorque = torque;
        wheelColliders[3].motorTorque = torque;

        // braking
        currentBrake = handbrakeInput > 0.5f ? brakeTorque : (Input.GetKey(KeyCode.LeftShift) ? brakeTorque * 0.5f : 0f);
        for (int i = 0; i < wheelColliders.Length; i++)
        {
            // optional: only rear wheels for handbrake
            wheelColliders[i].brakeTorque = currentBrake;
        }
    }

    void ApplyDownforce()
    {
        rb.AddForce(-transform.up * downforce * rb.velocity.sqrMagnitude);
    }

    void LimitSpeed()
    {
        if (rb.velocity.magnitude > maxSpeed)
        {
            rb.velocity = rb.velocity.normalized * maxSpeed;
        }
    }

    void UpdateWheelVisuals()
    {
        for (int i = 0; i < wheelColliders.Length; i++)
        {
            Quaternion rot;
            Vector3 pos;
            wheelColliders[i].GetWorldPose(out pos, out rot);
            if (wheelMeshes[i] != null)
            {
                wheelMeshes[i].position = pos;
                wheelMeshes[i].rotation = rot;
            }
        }
    }
}