using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectAnim : MonoBehaviour {

	// Use this for initialization
	[SerializeField] Animator anim;
	void Start () {
		anim = GetComponent<Animator>();	
	}
	
	// Update is called once per frame
	void Update () {
	}

	public void LeftPunch()
	{
		//play animation
	}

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
}
