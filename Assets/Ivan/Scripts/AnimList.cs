using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimList : MonoBehaviour {

	public delegate void PlayAnimation();
	[SerializeField] List<PlayAnimation> atkList = new List<PlayAnimation>();
	[SerializeField] List<PlayAnimation> defList = new List<PlayAnimation>();
	public enum Stage
	{
		ATTACK, DEFEND, PLAY, NEW, WALK
	};
	Stage stage;

	// Use this for initialization
	void Start () 
	{
	}

	// Update is called once per frame
	void Update ()
	{
		switch(stage)
		{
			case Stage.ATTACK:
			break;
			case Stage.DEFEND:
			break;
			case Stage.WALK:
			break;
			case Stage.PLAY:
			PlayAnim();
			break;
			case Stage.NEW:
			ClearList();
			break;
		}
	}
	
	public void AddAtkAnimation(PlayAnimation attack_Anim) 
	{
		atkList.Add(attack_Anim);
	}

	public void AddDefAnimation(PlayAnimation defend_anim) 
	{
		atkList.Add(defend_anim);
	}

	void PlayAnim()
	{
		for(int i = 0; i<atkList.Count; i++)
			atkList[i]();
		for(int i = 0; i<defList.Count; i++)
			defList[i]();
	}

	void ClearList()
	{
		atkList.Clear();
		defList.Clear();
	}
}