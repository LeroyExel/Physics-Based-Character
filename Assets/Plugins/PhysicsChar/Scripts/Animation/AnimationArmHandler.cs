using UnityEngine;



public class AnimationArmHandler : AnimationHandler
{

    public AnimationWithDelay[] LeftMoveRightPoses;
    public AnimationWithDelay[] RightMoveLeftPoses;
    public AnimationWithDelay[] LeftPoses;
    public AnimationWithDelay[] RightPoses;


    public override void HandleLeftHandAnimation(bool cancelled)
    {
        if (!cancelled)
        {
            if (!LeftUp && !RightUp)
            {
                InputArmController.armController.PoseHandler.Animation(LeftPoses, ReturnAfter, RestPose, cancelled);
                LeftUp = true;
            }
        }
        else
        {
            InputArmController.armController.PoseHandler.Animation(LeftPoses, ReturnAfter, RestPose, cancelled);
            LeftUp = false;
        }
    }

    public override void HandleRightHandAnimation(bool cancelled)
    {
        if (!cancelled)
        {
            if (!RightUp && !LeftUp)
            {
                InputArmController.armController.PoseHandler.Animation(RightPoses, ReturnAfter, RestPose, cancelled);
                RightUp = true;
            }
        }
        else
        {
            InputArmController.armController.PoseHandler.Animation(RightPoses, ReturnAfter, RestPose, cancelled);
            RightUp = false;
        }
    }

   
}