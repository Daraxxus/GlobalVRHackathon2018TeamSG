using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent((typeof(SelectAnim)))]
public class MainMenuPlayAnimation : MonoBehaviour
{
    private SelectAnim animPlayer;
    private bool punch = true;

    // Use this for initialization
    void Start()
    {
        animPlayer = GetComponent<SelectAnim>();
        StartCoroutine(PlayRandomAnimation());
    }


    IEnumerator PlayRandomAnimation()
    {
        while (punch)
        {
            if (Random.Range(0, 2) == 0)
            {
                animPlayer.PlayAnim(MoveSet.LeftPunch);
                animPlayer.Anim.speed = 1.0f;
                yield return new WaitForSeconds(2f);
                animPlayer.Anim.speed = 0.8f;
            }
            else
            {
                animPlayer.PlayAnim(MoveSet.RightPunch);
                animPlayer.Anim.speed = 0.7f;
                yield return new WaitForSeconds(2f);
                animPlayer.Anim.speed = 0.8f;
            }
        }
    }
}
