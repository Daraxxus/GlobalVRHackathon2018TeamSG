using UnityEngine;
using VRTK;

public class MoveTracker : MonoBehaviour
{
    private VRTK_ControllerReference leftRef;
    private VRTK_ControllerReference rightRef;
    [SerializeField] private float punchAngleSensitivity;
    [SerializeField] private float punchSpeedThreshhold;

    private void Start()
    {
        leftRef = VRTK_ControllerReference.GetControllerReference(SDK_BaseController.ControllerHand.Left);
        rightRef = VRTK_ControllerReference.GetControllerReference(SDK_BaseController.ControllerHand.Right);
    }

    private bool PunchDetected(Vector3 moveVelocity)
    {
        if(moveVelocity.magnitude > punchSpeedThreshhold)
        {
            if (Vector3.Angle(moveVelocity, Vector3.forward) < punchAngleSensitivity)
            {
                return true;
            } 
        }

        return false;
    }
}
