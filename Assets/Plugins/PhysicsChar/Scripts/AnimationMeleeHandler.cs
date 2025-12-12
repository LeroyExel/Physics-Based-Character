using System;
using UnityEditor.Rendering;
using UnityEngine;

public class AnimationMeleeHandler : AnimationHandler
{
    public AnimationWithDelay[] Pose;

    public override void HandleLeftHandAnimation(bool cancelled)
    {
        if (!cancelled)
        {
            //InputArmController.armController.PoseHandler.SpawnedObject.GetComponent<Weapon>().ShootGun();
        }
    }

    public override void HandleRightHandAnimation(bool cancelled)
    {
        if (!cancelled)
        {
            Debug.Log("Aim");
            if (!RightUp && !LeftUp)
            {
                InputArmController.armController.PoseHandler.Animation(Pose, ReturnAfter, RestPose, cancelled);
                RightUp = true;
            }
        }
        else
        {
            InputArmController.armController.PoseHandler.Animation(Pose, ReturnAfter, RestPose, true);
            RightUp = false;
        }
    }

    public override void HandleBothHandsAnimation(bool cancelled)
    {

    }
}
