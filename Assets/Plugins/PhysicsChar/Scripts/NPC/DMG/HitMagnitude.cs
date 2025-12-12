using UnityEngine;

public class HitMagnitude : MonoBehaviour
{
    private Rig rig;

    [Header("Impact Settings")]
    public float minImpactVelocity = 1f;   // ignore small bumps
    public float maxImpactVelocity = 15f;  // cap large hits
    public float sensitivity = 1f;         // scales damage taken
    public float regenSpeed = 2f;          // how fast health regenerates per second

    private void Start()
    {
        rig = GetComponentInParent<Rig>();
    }

    private void Update()
    {
        // Regenerate health when below full
        if (rig.control < 1f)
        {
            rig.control = Mathf.MoveTowards(rig.control, 1f, regenSpeed * Time.deltaTime);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        float velocityMag = collision.relativeVelocity.magnitude;   

        if (velocityMag >= minImpactVelocity)
        {
            // Normalize velocity into [0,1]
            float normalized = Mathf.InverseLerp(minImpactVelocity, maxImpactVelocity, velocityMag);

            // Apply sensitivity scaling
            float damage = Mathf.Clamp01(normalized * sensitivity);

            // Subtract damage from control (health)
            rig.control = Mathf.Clamp01(rig.control - damage);

            Debug.Log($"Impact velocity: {velocityMag}, Took {damage} damage, Health now: {rig.control}");
        }
    }
}
