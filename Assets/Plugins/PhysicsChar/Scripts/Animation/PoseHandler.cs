using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PoseHandler : MonoBehaviour
{

    public PosePreset CurrentTargetPose;

    public Transform RotationObject;
    public Transform CameraObject;

    public GameObject SpawnedObject;
    public bool WeaponSpawned = false;

    Rig data;

    public float drag = 0.05f;
    public float control = 1f;

    public bool DoingAnimation = false;


    public float rotP;
    private void Start()
    {
        data = transform.parent.parent.GetComponentInChildren<Rig>();
    }

    private void FixedUpdate()
    {
        if (CurrentTargetPose != null)
        {
            // If CurrentTargetPose has weapon data (either WeaponPosePreset or MeleePosePreset)
            if (CurrentTargetPose is IWeaponPose weaponPose)
            {
                HandleWeaponPreset(weaponPose);
            }
            else
            {
                // If no weapon → destroy spawned one
                if (SpawnedObject)
                {
                    WeaponSpawned = false;
                    Destroy(SpawnedObject);
                }
            }

            // Apply body rotation
            CurrentTargetPose.transform.rotation = RotationObject.rotation;

            if (CurrentTargetPose.LetHeadMovement)
            {
                CurrentTargetPose.transform.rotation =
                    Quaternion.Euler(CameraObject.rotation.eulerAngles.x,
                                     RotationObject.rotation.eulerAngles.y,
                                     RotationObject.rotation.eulerAngles.z);
            }

            DoPose(CurrentTargetPose);
        }
    }

    private void HandleWeaponPreset(IWeaponPose preset)
    {
        if (!WeaponSpawned)
        {
            SpawnedObject = Instantiate(
                preset.Weapon,
                Vector3.zero,
                Quaternion.identity,
                data.allRigs[8].transform
            );

            if (SpawnedObject)
            {
                SpawnedObject.transform.localPosition = preset.PositionOffset;
                SpawnedObject.transform.localRotation = Quaternion.Euler(preset.RotationOffset);
                WeaponSpawned = true;
            }
        }
        else
        {
            SpawnedObject.transform.localPosition = preset.PositionOffset;
            SpawnedObject.transform.localRotation = Quaternion.Euler(preset.RotationOffset);
        }
    }


    void DoPose(PosePreset p)
    {
        int num = -1;
        foreach (Rigidbody i in data.allRigs)
        {
            try
            {
                num++;
                Transform pose = p.GetPose(num);
                Follow(i, pose, p, false, true, 1);
            }
            catch (System.Exception e)
            {
            }
        }
    }
    public void Animation(AnimationWithDelay[] poses, bool ReturnAfter, PosePreset restPose, bool cancelled)
    {
        Debug.Log(cancelled);
        if (cancelled) { CurrentTargetPose = restPose;
            StopAllCoroutines();
            return;
        }
        DoingAnimation = true;
        StartCoroutine(AnimationSequence(poses, ReturnAfter, restPose));
    }

    IEnumerator AnimationSequence(AnimationWithDelay[] poses, bool Return, PosePreset rest)
    {
        foreach (AnimationWithDelay pose in poses)
        {
            yield return StartCoroutine(ChangePose(pose.delay, pose.preset));
        }
        if (Return) { CurrentTargetPose = rest; }
        DoingAnimation = false;
    }

    IEnumerator ChangePose(float Time, PosePreset NextPose)
    {
        CurrentTargetPose.transform.rotation = Quaternion.Euler(Vector3.zero);
        CurrentTargetPose = NextPose;
        yield return new WaitForSeconds(Time);
    }

    private void Follow(Rigidbody rig, Transform target, PosePreset pose, bool localAnim = false, bool disableStanding = true, float multiplier = 1f)
    {
        Vector3 forward = target.forward;
        Vector3 up = target.up;
        Vector3 vector = (0f - Vector3.Angle(forward, rig.transform.forward)) * Vector3.Cross(forward, rig.transform.forward).normalized;
        Vector3 vector2 = (0f - Vector3.Angle(up, rig.transform.up)) * Vector3.Cross(up, rig.transform.up).normalized;
        rig.AddTorque(Time.fixedDeltaTime * data.control * 200f * multiplier * rotP * (vector + vector2), ForceMode.Acceleration);
        rig.angularVelocity -= rig.angularVelocity * drag * multiplier * control;
        Vector3 position = target.position;
        Vector3 vector3 = position - rig.transform.position;
        //rig.AddForce(vector3 * 200f * multiplier * control * P * Time.fixedDeltaTime, ForceMode.Acceleration);
        rig.linearVelocity -= rig.linearVelocity * drag * multiplier * control;
    }

}

[Serializable]
public class AnimationWithDelay
{
    public PosePreset preset;
    public float delay;
}

