using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectAnim : MonoBehaviour {

	// Use this for initialization
	[SerializeField] Animator anim;
    public Animator Anim { get { return anim; } }

	void Start () {
		anim = GetComponent<Animator>();
	}
	
	// Update is called once per frame
	void Update () {
	}
	public void PlayAnim (MoveSet moveSetToPlay)
	{
		switch(moveSetToPlay)
		{
			case MoveSet.RightPunch:
			RightPunch();
			break;
			case MoveSet.LeftPunch:
			LeftPunch();
			break;
			case MoveSet.DodgeLeft:
			Ldodge();
			break;
			case MoveSet.DodgeRight:
			Rdodge();
			break;
			case MoveSet.Neutral:
			break;
		}
	}
	public float Entry()
	{
		if(anim.GetCurrentAnimatorStateInfo(0).IsName("Fighting Idle"))
		{
			anim.SetTrigger("entry");
			return anim.GetCurrentAnimatorClipInfo(0).Length;
		}
			
		return 0f;
	}

	public void LeftPunch()
	{
		//play animation
		if(anim.GetCurrentAnimatorStateInfo(0).IsName("Fighting Idle"))
		{
			anim.SetTrigger("jab");
			AudioManager.Instance.PlayMovement();
		}
	}
	[ContextMenu("oi")]
	public void RightPunch()
	{
		//play animation
		if(anim.GetCurrentAnimatorStateInfo(0).IsName("Fighting Idle"))
			anim.SetTrigger("cross");
	}

	public void L_UpperCut()
	{
		//play animation
	}

	public void R_UpperCut()
	{
		//play animation
	}

	public void Ldodge()
	{
		//play animation
		if(anim.GetCurrentAnimatorStateInfo(0).IsName("Fighting Idle"))
			anim.SetTrigger("Ldodge");
	}

	public void Rdodge()
	{
		//play animation
		if(anim.GetCurrentAnimatorStateInfo(0).IsName("Fighting Idle"))
			anim.SetTrigger("Rdodge");
	}
	public void Hit()
	{
		//play animation
		if(anim.GetCurrentAnimatorStateInfo(0).IsName("Fighting Idle"))
		{
			anim.SetTrigger("hit");
			AudioManager.Instance.PlayHit();
		}
		
	}

	public void VictoryAnim()
	{
		//play animation
		if(anim.GetCurrentAnimatorStateInfo(0).IsName("Fighting Idle"))
			anim.SetTrigger("win");
	}

	public void LoseAnim()
	{
		//play animation
		if(anim.GetCurrentAnimatorStateInfo(0).IsName("Fighting Idle"))
			anim.SetTrigger("lose");
	}
}
