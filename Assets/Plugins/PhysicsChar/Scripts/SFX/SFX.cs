using System.Collections;
using UnityEngine;

public class SFX : MonoBehaviour
{
    public static void PlaySoundAt(Vector3 pos, AudioClip clip, float DestroyAfter, float minPitch, float maxPitch)
    {
        if (clip != null)
        {
            GameObject sfx = new GameObject("SFX");
            sfx.transform.position = pos;
            AudioSource source = sfx.AddComponent<AudioSource>();
            source.pitch = Random.Range(minPitch, maxPitch);
            source.clip = clip;
            source.Play();
            Destroy(sfx, DestroyAfter);
        }
    }
}
