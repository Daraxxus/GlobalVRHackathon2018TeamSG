using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class PlayerFighter : MonoBehaviourPun, IPunInstantiateMagicCallback {
	private int playerNumber;
	[SerializeField] private GameObject explosion;
	[SerializeField] private GameObject teleport;

	[SerializeField] private Renderer[] renderers;

	public void OnPhotonInstantiate (PhotonMessageInfo info) {
		Instantiate (teleport, this.transform.position, this.transform.rotation).SetActive (true);
		object[] data = info.photonView.InstantiationData;
		playerNumber = (int) data[0];
		switch (playerNumber) {
			case 1:
				GameManager.Instance.Player1.FighterAnim = this.GetComponent<SelectAnim> ();
				break;
			case 2:
				GameManager.Instance.Player2.FighterAnim = this.GetComponent<SelectAnim> ();
				break;
		}
	}
	public void RPCResetPos (bool explodeOnly = false) {
		photonView.RPC ("ResetPosition", RpcTarget.AllViaServer, explodeOnly);
	}

	[PunRPC]
	public void ResetPosition (bool explodeOnly) {
		StartCoroutine (ExplodeAndTeleport (explodeOnly));
	}

	public IEnumerator ExplodeAndTeleport (bool explodeOnly) {
		var explode = Instantiate (explosion, this.transform.position, this.transform.rotation);
		explode.SetActive (true);
		Destroy(explode, 2f);
		yield return new WaitForSeconds (0.1f);
		foreach (Renderer ren in renderers) {
			ren.enabled = false;
		}

		if (!explodeOnly) {
			yield return new WaitForSeconds (2.5f);
			Transform spawnPoint = FindObjectOfType<PhotonManager> ().FighterSpawnPoints[playerNumber - 1];
			transform.position = spawnPoint.position;
			transform.rotation = spawnPoint.rotation;
			var tele = Instantiate (teleport, this.transform.position, this.transform.rotation);
			tele.SetActive(true);
			Destroy(tele, 6f);

			foreach (Renderer ren in renderers) {
				ren.enabled = true;
			}
		}
	}
}