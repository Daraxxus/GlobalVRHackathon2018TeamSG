using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Pun.UtilityScripts;
using UnityEngine;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class PlayerBoxer : MonoBehaviourPunCallbacks, IPunInstantiateMagicCallback, IPunObservable {
    public int HP { get; set; }
	[SerializeField] private Renderer mesh;
	private int playerNumber;
    public MoveTracker MyMoveTracker { get; private set; }

    void Awake()
    {
        MyMoveTracker = GetComponent<MoveTracker>();
    }

	public void OnPhotonInstantiate (PhotonMessageInfo info) {

		playerNumber = int.Parse (info.Sender.NickName);

		gameObject.name = string.Format ("Player {0}", playerNumber);
		switch (playerNumber) {
			case 1:
				if (!GameManager.Instance.Player1) GameManager.Instance.Player1 = this;
				break;
			case 2:
				if (!GameManager.Instance.Player2) GameManager.Instance.Player2 = this;
				break;
		}
		mesh.material.SetColor ("_Color", GetColor (playerNumber));
		if (info.Sender.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber) {
			Debug.Log (info.Sender.ActorNumber.ToString () + PhotonNetwork.LocalPlayer.ActorNumber.ToString ());
			Hashtable newProps = new Hashtable { { PhotonManager.PLAYER_LOADED_LEVEL, true } };
			PhotonNetwork.LocalPlayer.SetCustomProperties (newProps);
		}
	}

	public void PlayMoveOnNetwork (MoveSet move) {
		photonView.RPC ("NetworkMove", RpcTarget.AllViaServer, (byte) move);
	}

	[PunRPC]
	private void NetworkMove (byte moveByte) {
		MoveSet newMove = (MoveSet) moveByte;
		Debug.Log (string.Format ("Player {0} did {1}.", playerNumber, newMove));
		//Play Anim
		GetComponent<SelectAnim> ().PlayAnim (newMove);
	}
	private Color GetColor (int colorChoice) {
		switch (colorChoice) {
			case 0:
				return Color.red;
			case 1:
				return Color.green;
			case 2:
				return Color.blue;
			case 3:
				return Color.yellow;
			case 4:
				return Color.cyan;
			case 5:
				return Color.grey;
			case 6:
				return Color.magenta;
			case 7:
				return Color.white;
		}

		return Color.black;
	}

    public byte MoveToByte(MoveSet move)
    {
        return (byte)move;
    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(MoveToByte(MyMoveTracker.currentDetectedMove != null ? MyMoveTracker.currentDetectedMove.Move : MoveSet.Neutral));
        }
        else
        {
            MyMoveTracker.currentDetectedMove = MyMoveTracker.MoveSetToBaseMove((MoveSet)((byte)stream.ReceiveNext()));
        }
    }
}