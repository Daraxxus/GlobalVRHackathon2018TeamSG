using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent((typeof(SelectAnim)))]
public class MainMenuPlayAnimation : MonoBehaviour {
    private SelectAnim animPlayer;

	// Use this for initialization
	void Start () {
        animPlayer = GetComponent<SelectAnim>();	
	}
	
	// Update is called once per frame
	void Update () {
        PlayRandomAnimation();
	}

    void PlayRandomAnimation()
    {
        if (Random.Range(0, 2) % 2 == 0)
        {
            animPlayer.PlayAnim(MoveSet.LeftPunch);
        }
        else
        {
            animPlayer.PlayAnim(MoveSet.RightPunch);
        }
    }
}
