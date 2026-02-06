using UnityEngine;

public class SkidDetector : MonoBehaviour
{
    public WheelCollider wheel;
    public ParticleSystem skidSmokePrefab;
    ParticleSystem currentSmoke;

    void Update()
    {
        WheelHit hit;
        if (wheel.GetGroundHit(out hit))
        {
            if (Mathf.Abs(hit.forwardSlip) > 0.4f || Mathf.Abs(hit.sidewaysSlip) > 0.6f)
            {
                if (currentSmoke == null)
                    currentSmoke = Instantiate(skidSmokePrefab, hit.point, Quaternion.identity, null);
                else
                    currentSmoke.transform.position = hit.point;
            }
            else
            {
                if (currentSmoke != null) { currentSmoke.Stop(); currentSmoke = null; }
            }
        }
    }
}