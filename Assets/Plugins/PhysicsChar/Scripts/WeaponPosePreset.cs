using UnityEngine;

public class WeaponPosePreset : PosePreset, IWeaponPose
{
    public Vector3 positionOffset;
    public Vector3 rotationOffset;
    public Transform RotationObject;
    public Rigidbody WeaponHolders;

    // Implement interface properties
    GameObject IWeaponPose.Weapon => Weapon != null ? Weapon.gameObject : null;
    Vector3 IWeaponPose.PositionOffset => positionOffset;
    Vector3 IWeaponPose.RotationOffset => rotationOffset;

    private void OnDrawGizmos()
    {
        if (WeaponHolders == null || RotationObject == null) return;

        Vector3 worldPos = WeaponHolders.transform.position + positionOffset;

        RotationObject.localRotation = Quaternion.Euler(rotationOffset);
        RotationObject.position = worldPos;

        // Draw gizmos
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(worldPos, 0.1f);

        Gizmos.color = Color.blue;
        Gizmos.DrawRay(RotationObject.position, RotationObject.forward * 2f);

        Gizmos.color = Color.red;
        Gizmos.DrawRay(RotationObject.position, RotationObject.right * 1f);

        Gizmos.color = Color.green;
        Gizmos.DrawRay(RotationObject.position, RotationObject.up * 1f);
    }
}