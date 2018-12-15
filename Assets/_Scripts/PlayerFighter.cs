using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class PlayerFighter : MonoBehaviourPun, IPunInstantiateMagicCallback {
	private int playerNumber;
	[SerializeField] private GameObject explosion;
	[SerializeField] private GameObject teleport;
	[SerializeField] private ParticleSystem damagedPS;
	[SerializeField] private Renderer[] renderers;
	public bool damaged;

	public void OnPhotonInstantiate (PhotonMessageInfo info) {
		var tele = Instantiate (teleport, this.transform.position, this.transform.rotation);
		tele.SetActive (true);
		Destroy (tele, 6f);
		object[] data = info.photonView.InstantiationData;
		playerNumber = (int) data[0];
		switch (playerNumber) {
			case 1:
				GameManager.Instance.Player1.MyFighter = this;
				GameManager.Instance.Player1.FighterAnim = this.GetComponent<SelectAnim> ();
				break;
			case 2:
				GameManager.Instance.Player2.MyFighter = this;
				GameManager.Instance.Player2.FighterAnim = this.GetComponent<SelectAnim> ();
				break;
		}
		foreach(RFX4_EffectSettingColor colorer in GetComponentsInChildren<RFX4_EffectSettingColor>()){
			colorer.Color = PlayerBoxer.GetColor(playerNumber);
		}
	}

	public void RPCPlayDamaged () {
		photonView.RPC ("PlayDamaged", RpcTarget.AllViaServer);
	}
	public void RPCStopDamaged () {
		photonView.RPC ("StopDamaged", RpcTarget.AllViaServer);
	}
	public void RPCResetPos (bool explodeOnly = false) {
		photonView.RPC ("ResetPosition", RpcTarget.AllViaServer, explodeOnly);
	}
	

	[PunRPC]
	public void StopDamaged () {
		damaged = false;
		damagedPS.Stop ();
	}

	[PunRPC]
	public void PlayDamaged () {
		if (!damaged)
			StartCoroutine (DamagedLoop ());
	}

	public IEnumerator DamagedLoop () {
		damaged = true;
		while (damaged) {
			damagedPS.Play ();
			yield return new WaitForSeconds (damagedPS.main.duration);
		}
	}

	[PunRPC]
	public void ResetPosition (bool explodeOnly) {
		StartCoroutine (ExplodeAndTeleport (explodeOnly));
	}

	public IEnumerator ExplodeAndTeleport (bool explodeOnly) {
		var explode = Instantiate (explosion, this.transform.position, this.transform.rotation);
		explode.SetActive (true);
		Destroy (explode, 2f);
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
			tele.SetActive (true);
			Destroy (tele, 6f);

			foreach (Renderer ren in renderers) {
				ren.enabled = true;
			}
		}
	}
}