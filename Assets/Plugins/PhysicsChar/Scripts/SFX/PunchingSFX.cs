using UnityEngine;

public class PunchingSFX : MonoBehaviour
{
    [SerializeField] private float minImpactVelocity = 5f;
    [SerializeField] float minPitch;
    [SerializeField] float maxPitch;
    [SerializeField] private AudioClip punchSound;

    private void OnCollisionEnter(Collision collision)
    {
        // Check the magnitude of the relative velocity
        if (collision.relativeVelocity.magnitude >= minImpactVelocity)
        {
            if (punchSound != null)
            {
                SFX.PlaySoundAt(collision.contacts[0].point, punchSound, 2f, minPitch, maxPitch);
            }
        }
    }
}
