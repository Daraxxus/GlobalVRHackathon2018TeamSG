using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
public class AudioManager : Singleton<AudioManager> {

	[SerializeField] AudioSource metronome;
	[SerializeField] AudioSource bell;
	[SerializeField] List<AudioSource> audienceList;
	[SerializeField] AudioSource beep;
	[SerializeField] List<AudioSource> hitSoundList;
	[SerializeField] AudioSource movement;
	[SerializeField] AudioSource win;
	[SerializeField] AudioSource lose;
	private PhotonView photonView;

	// Use this for initialization
	void Start () {
		photonView = GetComponent<PhotonView> ();
	}

	// Update is called once per frame
	void Update () {
		//PlayAudience();
	}

	public void RPCPlayAudience () {
		photonView.RPC ("PlayAudience", RpcTarget.AllViaServer);
	}
	public void RPCPlayMetronome () {
		photonView.RPC ("PlayMetronome", RpcTarget.AllViaServer);
	}
	public void RPCPlayBeep () {
		photonView.RPC ("PlayBeep", RpcTarget.AllViaServer);
	}
	public void RPCPlayBell () {
		photonView.RPC ("PlayBell", RpcTarget.AllViaServer);
	}
	// public void RPCPlayHit () {
	// 	photonView.RPC ("PlayHit", RpcTarget.AllViaServer);
	// }
	// public void RPCPlayMovement () {
	// 	photonView.RPC ("PlayMovement", RpcTarget.AllViaServer);
	// }
	// public void RPCPlayWin (Photon.Realtime.Player player) {
	// 	photonView.RPC ("PlayWin", player);
	// }
	// public void RPCPlayLose (Photon.Realtime.Player player) {
	// 	photonView.RPC ("PlayLose", player);
	// }

	[PunRPC]
	public void PlayAudience () {
		foreach (AudioSource audience in audienceList) {
			if (!audience.isPlaying)
				audience.Play ();
			audience.loop = true;
		}
	}

	[PunRPC]
	public void PlayMetronome () {
		if (!metronome.isPlaying)
			metronome.Play ();
	}

	[PunRPC]
	public void PlayBeep () {
		if (!beep.isPlaying)
			beep.Play ();
		else {
			beep.Stop ();
			beep.Play ();
		}
	}

	[PunRPC]
	public void PlayBell () {
		if (!bell.isPlaying)
			bell.Play ();
	}

	public void PlayHit () {
		foreach (AudioSource hit in hitSoundList) {
            hit.Stop ();
            hit.Play ();
		}
	}

	public void PlayMovement () {
		if (!movement.isPlaying)
			movement.Play ();
	}

	public void PlayWin () {
		if (!win.isPlaying)
			win.Play ();
	}

	public void PlayLose () {
		if (!lose.isPlaying)
			lose.Play ();
	}
}