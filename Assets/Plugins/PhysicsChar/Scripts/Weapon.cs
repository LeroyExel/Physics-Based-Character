using System;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Transform Point; // Fire point (where the bullet spawns)
    public GameObject MuzzleParticles;
    public BulletType BulletType;

    public void ShootGun()
    {
        // Spawn muzzle flash
        if (MuzzleParticles != null)
            Instantiate(MuzzleParticles, Point.position, Point.rotation);

        Rigidbody parentRb = transform.parent.GetComponent<Rigidbody>();
        if (parentRb != null)
            parentRb.AddForce(-Point.forward * BulletType.GunRecoil, ForceMode.Impulse);

        if (BulletType.Bullet != null)
        {
            GameObject bulletObj = Instantiate(BulletType.Bullet, Point.position, Point.rotation);

            Rigidbody rb = bulletObj.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(Point.forward * BulletType.BulletSpeed, ForceMode.Impulse);
            }
        }
    }
}

[Serializable]
public class BulletType
{
    public GameObject Bullet;
    public float GunRecoil = 5f;     // force applied back on gun
    public float BulletSpeed = 50f;  // speed of bullet projectile
}
