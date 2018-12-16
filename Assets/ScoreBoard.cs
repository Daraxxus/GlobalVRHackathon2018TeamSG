using Photon.Pun;
using System.Collections;
using TMPro;
using UnityEngine;

public class ScoreBoard : MonoBehaviourPun
{
    [SerializeField] private TextMeshProUGUI scoreBoardLeft;
    [SerializeField] private TextMeshProUGUI scoreBoardRight;
    public static ScoreBoard instance;

    private void Start()
    {
        if (instance == null)
            instance = this;
    }

    public void UpdateBoard(bool isPlayer1, int score)
    {
        photonView.RPC("RPCBoard", RpcTarget.AllViaServer, isPlayer1, score);
    }

    [PunRPC]
    public void RPCBoard(bool isPlayer1, int score)
    {
    if (isPlayer1)
    {
        scoreBoardLeft.text = score.ToString();
        UpdateScore(scoreBoardLeft);
    }
    else
    {
        scoreBoardRight.text = score.ToString();
        UpdateScore(scoreBoardRight);
    }
    }

    private IEnumerator UpdateScore(TextMeshProUGUI scoreBoard)
    {
        for (int i = 0; i < 5; i++)
        {
            scoreBoard.fontSize++;
            yield return new WaitForSeconds(0.02f);
        }
        for (int i = 0; i < 5; i++)
        {
            scoreBoard.fontSize--;
            yield return new WaitForSeconds(0.02f);
        }
    }
}