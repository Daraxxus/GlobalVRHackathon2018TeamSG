using Photon.Pun;
using UnityEngine;
using VRTK;

public class MoveTracker : MonoBehaviourPunCallbacks {
    private readonly VRTK_ControllerReference leftRef;
    private readonly VRTK_ControllerReference rightRef;
    [SerializeField] private float punchAngleSensitivity;
    [SerializeField] private float punchSpeedThreshhold;
    [SerializeField] private float dodgeSensitivity;
    [SerializeField] private Transform mesh;

    [SerializeField] public BaseMove currentDetectedMove { get; set; }
    public BaseMove leftPunch;
    public BaseMove rightPunch;
    public BaseMove leftDodge;
    public BaseMove rightDodge;
    private Transform vrCamera;
    public bool isAttackMode { get; set; } = true;
    private bool initialised = false;
    private bool moveChanged = false;
    private BaseMove prevMove;

    public void RPCAttackMode (bool value) {
        photonView.RPC ("ToggleAttack", RpcTarget.All, value);
    }

    [PunRPC]
    private void ToggleAttack (bool value) {
        isAttackMode = value;
    }
    private void Initialise () {
        
        vrCamera = VRTK_DeviceFinder.HeadsetCamera ();

        if (!vrCamera)
            return;

        initialised = true;
        VRTK_SDKManager.instance.loadedSetup.actualBoundaries.transform.SetPositionAndRotation(transform.position, transform.rotation);
        //vrCamera.root.transform.position = transform.position;
        mesh.gameObject.SetActive (false);
        prevMove = currentDetectedMove;
    }

    public BaseMove MoveSetToBaseMove (MoveSet move) {
        switch (move) {
            case MoveSet.RightPunch:
                return rightPunch;
            case MoveSet.LeftPunch:
                return leftPunch;
            case MoveSet.DodgeRight:
                return rightDodge;
            case MoveSet.DodgeLeft:
                return leftDodge;
            case MoveSet.Neutral:
                break;
        }

        return null;
    }

    private void Update () {
        if (!photonView.IsMine) {
            return;
        }

        if (!initialised) {
            Initialise ();
            return;
        }

        if (isAttackMode) {
            //Debug.Log("Left velocity " + SteamVR_Controller.Input(1).velocity + " right velocity " + SteamVR_Controller.Input(2).velocity);
            if (PunchDetected (SteamVR_Controller.Input (1).velocity) || Input.GetKey (KeyCode.A)) {
                currentDetectedMove = leftPunch;
            } else if (PunchDetected (SteamVR_Controller.Input (2).velocity) || Input.GetKey (KeyCode.D)) {
                currentDetectedMove = rightPunch;
            } else {
                currentDetectedMove = null;
            }
        } else {
            float angle = vrCamera.localEulerAngles.z > 180 ? vrCamera.localEulerAngles.z - 360 : vrCamera.localEulerAngles.z;

            if (angle > dodgeSensitivity || Input.GetKey (KeyCode.Z)) {
                currentDetectedMove = leftDodge;
                //Debug.Log (currentDetectedMove.Move);
            } else if (angle < -dodgeSensitivity || Input.GetKey (KeyCode.C)) {
                currentDetectedMove = rightDodge;
                //Debug.Log (currentDetectedMove.Move);
            } else {
                currentDetectedMove = null;
                //Debug.Log (currentDetectedMove?.Move);
            }
        }

        if (prevMove != currentDetectedMove) {
            prevMove = currentDetectedMove;

            if (currentDetectedMove?.Move != MoveSet.Neutral) {
                //play anim
            }
        }
    }

    private bool PunchDetected (Vector3 moveVelocity) {
        if (moveVelocity.magnitude > punchSpeedThreshhold) {
            if (Vector3.Angle (moveVelocity, vrCamera.transform.right) < punchAngleSensitivity) {
                return true;
            }
        }

        return false;
    }
}