using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Pun.UtilityScripts;
using UnityEngine;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class PlayerBoxer : MonoBehaviourPunCallbacks, IPunInstantiateMagicCallback, IPunObservable {
	public int HP { get; set; }
	private int playerNumber;
	public MoveTracker MyMoveTracker { get; private set; }
	public SelectAnim MyAnim { get; private set; }
	public PlayerFighter MyFighter { get; set; }
	public SelectAnim FighterAnim { get; set; }

	[SerializeField] private Renderer mesh;

	void Awake () {
		MyMoveTracker = GetComponent<MoveTracker> ();
		MyAnim = GetComponent<SelectAnim> ();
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
			SpawnFighters (FindObjectOfType<PhotonManager> ().FighterSpawnPoints[playerNumber - 1]);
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
		FighterAnim.PlayAnim (newMove);
	}

	public void PlayPlayerMoveOnNetwork (MoveSet move) {
		photonView.RPC ("NetworkPlayerMove", RpcTarget.AllViaServer, (byte) move);
	}

	[PunRPC]
	private void NetworkPlayerMove (byte moveByte) {
		MoveSet newMove = (MoveSet) moveByte;
		Debug.Log (string.Format ("Player {0} did {1}.", playerNumber, newMove));
		//Play Anim
		MyAnim.PlayAnim (newMove);
        if (photonView.IsMine)
            UIController.instance.PopText(newMove.ToString());
	}

	public void PlayEntryOnNetwork () {
		photonView.RPC ("NetworkEntry", RpcTarget.AllViaServer);
	}

	[PunRPC]
	private void NetworkEntry () {
		var time = FighterAnim.Entry ();
		// if(PhotonNetwork.IsMasterClient) GameManager.Instance.entryTime = time;
	}
	public static Color GetColor (int colorChoice) {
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

	public byte MoveToByte (MoveSet move) {
		return (byte) move;
	}

	public void SpawnFighters (Transform trans) {
		PhotonNetwork.Instantiate ("Fighter", trans.position, trans.rotation, 0, new object[1] { playerNumber });
	}
	public void OnPhotonSerializeView (PhotonStream stream, PhotonMessageInfo info) {
		if (stream.IsWriting) {
			stream.SendNext (MoveToByte (MyMoveTracker.currentDetectedMove != null ? MyMoveTracker.currentDetectedMove.Move : MoveSet.Neutral));
		} else {
			MyMoveTracker.currentDetectedMove = MyMoveTracker.MoveSetToBaseMove ((MoveSet) ((byte) stream.ReceiveNext ()));
		}
	}
}