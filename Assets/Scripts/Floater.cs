using UnityEngine;

public class Floater : MonoBehaviour
{
    public Rigidbody rb;
    public float depthBeforeSubmerged = 1f;
    public float displacementAmount = 3f;
    public int floaterCount = 1;
    public float waterDrag = 0.88f;
    public float waterAngularDrag = 0.5f;

    private void Reset()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        // Apply gravity divided by number of floaters
        rb.AddForceAtPosition(Physics.gravity / floaterCount, transform.position, ForceMode.Acceleration);

        // Get wave height from WaveManager
        if (WaveManager.Instance == null) return;
        float waveHeight = WaveManager.Instance.GetWaveHeightWeight(transform.position.x, transform.position.z);

        if (transform.position.y < waveHeight)
        {
            // Calculate displacement multiplier based on how submerged the object is
            float displacementMultiplier = Mathf.Clamp01((waveHeight - transform.position.y) / depthBeforeSubmerged);

            // Apply buoyancy force
            Vector3 buoyancyForce = new Vector3(0f, Mathf.Abs(Physics.gravity.y) * displacementMultiplier * displacementAmount, 0f);
            rb.AddForceAtPosition(buoyancyForce, transform.position, ForceMode.Acceleration);

            // Apply water linear drag
            rb.AddForce(-rb.linearVelocity * waterDrag * displacementMultiplier, ForceMode.Acceleration);

            // Apply water angular drag
            rb.AddTorque(-rb.angularVelocity * waterAngularDrag * displacementMultiplier, ForceMode.Acceleration);
        }
    }
}
