using UnityEngine;

public class ArmController : MonoBehaviour
{
    public PoseHandler PoseHandler;

    public AnimationHandler Active;

    private void Awake()
    {
        if (PoseHandler == null)
            PoseHandler = transform.parent.GetComponentInChildren<PoseHandler>();

        if (Active == null)
            Active = GetComponentInChildren<AnimationHandler>();
    }

    private void Start()
    {
        if (PoseHandler != null)
        {
            PoseHandler.CurrentTargetPose = Active.GetComponent<AnimationHandler>().RestPose;
        }
        else
        {
            Debug.LogError("PoseHandler not found!");
        }
    }




    public void ArmHandle(Hands hand, bool Cancelled) 
    {
        if (!Cancelled)
        {
            if (Active != null)
            {
                Active.RunAnimation(hand, false);
            }
        } else
        {
            if (Active != null)
            {
                Active.RunAnimation(hand, true);
            }
        }   

    }
}
