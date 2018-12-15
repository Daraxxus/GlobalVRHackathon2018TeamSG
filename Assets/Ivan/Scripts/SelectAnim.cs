using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class SelectAnim : MonoBehaviourPun {

	// Use this for initialization
	[SerializeField] Animator anim;
	public Animator Anim { get { return anim; } }

	// mini-fighter effects
	[SerializeField] private ParticleSystem hitLanded;
	[SerializeField] private GameObject punchLeft;
	[SerializeField] private GameObject punchRight;

	void Start () {
		anim = GetComponent<Animator> ();
	}

	// Update is called once per frame
	void Update () { }
	public void PlayAnim (MoveSet moveSetToPlay) {
		switch (moveSetToPlay) {
			case MoveSet.RightPunch:
				RightPunch ();
				break;
			case MoveSet.LeftPunch:
				LeftPunch ();
				break;
			case MoveSet.DodgeLeft:
				Ldodge ();
				break;
			case MoveSet.DodgeRight:
				Rdodge ();
				break;
			case MoveSet.Neutral:
                Neutral();
				break;
		}
	}
	public float Entry () {
		if (anim.GetCurrentAnimatorStateInfo (0).IsName ("Fighting Idle")) {
			anim.SetTrigger ("entry");
			return anim.GetCurrentAnimatorClipInfo (0).Length;
		}

		return 0f;
	}

	public void LeftPunch () {
		//play animation
		if (anim.GetCurrentAnimatorStateInfo (0).IsName ("Fighting Idle")) {
			anim.SetTrigger ("jab");
			PlayLPunch ();
			AudioManager.Instance.PlayMovement ();
		}
	}

	public void RightPunch () {
		//play animation
		if (anim.GetCurrentAnimatorStateInfo (0).IsName ("Fighting Idle")) {
			anim.SetTrigger ("cross");
			PlayRPunch ();
		}
	}

	public void L_UpperCut () {
		//play animation
	}

	public void R_UpperCut () {
		//play animation
	}

	public void Ldodge () {
		//play animation
		if (anim.GetCurrentAnimatorStateInfo (0).IsName ("Fighting Idle"))
			anim.SetTrigger ("Ldodge");
	}

	public void Rdodge () {
		//play animation
		if (anim.GetCurrentAnimatorStateInfo (0).IsName ("Fighting Idle"))
			anim.SetTrigger ("Rdodge");
	}

    public void Neutral()
    {
        //play animation
        if (anim.GetCurrentAnimatorStateInfo(0).IsName("Fighting Idle"))
        {
            anim.SetTrigger("neutral");
        }
    }

    [PunRPC]
	public void Hit () {
		//play animation
		if (anim.GetCurrentAnimatorStateInfo (0).IsName ("Fighting Idle")) {
			anim.SetTrigger ("hit");
			if (hitLanded != null)
				hitLanded.Play ();
			AudioManager.Instance.PlayHit ();
		}

	}

	[PunRPC]
	public void VictoryAnim () {
		//play animation
		if (anim.GetCurrentAnimatorStateInfo (0).IsName ("Fighting Idle")) {
			anim.SetTrigger ("win");
			if(photonView.IsMine) AudioManager.Instance.PlayWin ();
		}
	}

	[PunRPC]
	public void LoseAnim () {
		//play animation
		if (anim.GetCurrentAnimatorStateInfo (0).IsName ("Fighting Idle")) {
			anim.SetTrigger ("lose");
			if(photonView.IsMine) AudioManager.Instance.PlayLose ();
		}
	}

	public void RPCPlayHit () {
		photonView.RPC ("Hit", RpcTarget.AllViaServer);
	}
	public void RPCPlayWin () {
		AudioManager.Instance.PlayWin ();
		photonView.RPC ("VictoryAnim", RpcTarget.AllViaServer);
	}
	public void RPCPlayLose () {
		photonView.RPC ("LoseAnim", RpcTarget.AllViaServer);
	}
	
	public void PlayLPunch () {
		if (punchLeft != null)
			punchLeft.SetActive (true);
	}

	public void PlayRPunch () {
		if (punchRight != null)
			punchRight.SetActive (true);
	}
}