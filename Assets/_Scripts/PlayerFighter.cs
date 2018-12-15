using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class PlayerFighter : MonoBehaviour, IPunInstantiateMagicCallback {
	public void OnPhotonInstantiate (PhotonMessageInfo info) {
		object[] data = info.photonView.InstantiationData;
		int playerNumber = (int) data[0];
		switch (playerNumber) {
			case 1:
				GameManager.Instance.Player1.FighterAnim = this.GetComponent<SelectAnim> ();
				break;
			case 2:
				GameManager.Instance.Player2.FighterAnim = this.GetComponent<SelectAnim> ();
				break;
		}
	}
}