using UnityEngine;
using System;
using System.Collections.Generic;

// Interface for weapon poses
public interface IWeaponPose
{
    GameObject Weapon { get; }
    Vector3 PositionOffset { get; }
    Vector3 RotationOffset { get; }
}

// Base pose class
public class PosePreset : MonoBehaviour
{
    [Serializable]
    public class EnemyPoseTarget
    {
        public Transform target;
        public bool enabled = true;
    }

    [Header("Weapon")]
    public GameObject Weapon; // keep field here

    public enum PoseMask
    {
        All = 0,
        Top = 1
    }

    public List<EnemyPoseTarget> targets;
    public Transform Hip;
    public Transform Head;
    public PoseMask Mask;
    public bool LetHeadMovement;

    public Transform GetPose(int number)
    {
        if (targets[number].enabled)
            return targets[number].target;
        return null;
    }
}