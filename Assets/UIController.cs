using Photon.Pun;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public static UIController instance;
    [SerializeField] private float percent;
    [SerializeField] private Image p1hpBar;
    [SerializeField] private Image p1decreaseBar;
    [SerializeField] private Image p2hpBar;
    [SerializeField] private Image p2decreaseBar;
    [SerializeField] private Animator circleAnim;
    [SerializeField] private Image attackIconP1;
    [SerializeField] private Image defendIconP1;
    [SerializeField] private Image attackIconP2;
    [SerializeField] private Image defendIconP2;
    [SerializeField] private TextMeshProUGUI popupText;
    [SerializeField] private TextMeshProUGUI p1Tex;
    [SerializeField] private TextMeshProUGUI p2Tex;
    [SerializeField] private PhotonView photonView;
    private PlayerBoxer localPlayer;
    private bool isOne = false;

    private bool isPoppingUp = false;
    private Coroutine popup;
    private float origin;

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
        }

        Metronome.Instance.OnBeatDownEvent += OnTick;
        GameManager.Instance.OnPlayerHealthChangeEvent += OnHpChanged;
    }

    private void Update()
    {
        if (!localPlayer && GameManager.Instance?.Player1 && GameManager.Instance.Player2)
        {
            localPlayer = GameManager.Instance.Player1.photonView.IsMine ? GameManager.Instance.Player1 : GameManager.Instance.Player2;
            isOne = GameManager.Instance.Player1.photonView.IsMine;
            if (isOne)
            {
                p1Tex.color = new Color(1, 0.5f, 0);
            }
            else
            {
                p2Tex.color = new Color(1, 0.5f, 0);
            }
            return;
        }

        if (localPlayer != null)
        {
            UpdateMode(localPlayer.MyMoveTracker.isAttackMode);
        }
    }

    private void OnDisable()
    {
        Metronome.Instance.OnBeatDownEvent -= OnTick;
        GameManager.Instance.OnPlayerHealthChangeEvent -= OnHpChanged;
    }

    public void UpdateMode(bool isAttack)
    {
        if (isOne)
        {
            attackIconP1.enabled = isAttack;
            defendIconP1.enabled = !isAttack;
            attackIconP2.enabled = !isAttack;
            defendIconP2.enabled = isAttack;
        }
        else
        {
            attackIconP2.enabled = isAttack;
            defendIconP2.enabled = !isAttack;
            attackIconP1.enabled = !isAttack;
            defendIconP1.enabled = isAttack;
        }
    }

    public void ClearMode()
    {
        attackIconP1.enabled = false;
        defendIconP1.enabled = false;
    }

    [ContextMenu("TICKKKK")]
    public void OnTick()
    {
        photonView.RPC("SendTick", RpcTarget.AllViaServer);
    }

    [PunRPC]
    public void SendTick()
    {
        circleAnim.SetTrigger("TICK");
    }

    [ContextMenu("DEBUG BAR")]
    public void DebugBar()
    {
        UpdateHpBar1(percent);
    }



    public void OnHpChanged(float perc, GameManager.Players player)
    {
        switch (player)
        {
            case GameManager.Players.Player1:
                RPChp1(perc);
                break;
            case GameManager.Players.Player2:
                RPChp2(perc);
                break;
            default:
                break;
        }
    }


  
    public void RPChp1(float perc)
    {
        photonView.RPC("UpdateHpBar1", RpcTarget.AllViaServer, perc);
    }

    
    public void RPChp2(float perc)
    {
        photonView.RPC("UpdateHpBar2", RpcTarget.AllViaServer, perc);
    }

    [PunRPC]
    public void UpdateHpBar1(float perc)
    {
        StartCoroutine(UpdateBar(perc));
    }

    [PunRPC]
    public void UpdateHpBar2(float perc)
    {
        StartCoroutine(UpdateBar2(perc));
    }

    [ContextMenu("POPPPPOPOPOPOP")]
    public void DebugPopText()
    {
        PopText("DEBUGSS");
    }

    public void PopText(string popText)
    {
        if (isPoppingUp)
        {
            StopCoroutine(popup);
            popupText.text = " ";
            popupText.fontSize = origin;
        }

        popup = StartCoroutine(PopUpText(popText));
    }

    private IEnumerator PopUpText(string setText)
    {
        isPoppingUp = true;
        popupText.text = setText;
        origin = popupText.fontSize;
        float increment = popupText.fontSize + 10;
        while (popupText.fontSize < increment - 0.05f)
        {
            popupText.fontSize = Mathf.Lerp(popupText.fontSize, increment, 0.1f);
            yield return new WaitForSeconds(0.017f);
        }

        popupText.fontSize = increment;

        while (popupText.fontSize > origin + 0.05f)
        {
            popupText.fontSize = Mathf.Lerp(popupText.fontSize, origin, 0.1f);
            yield return new WaitForSeconds(0.017f);
        }

        popupText.fontSize = origin;
        popupText.text = "";
        isPoppingUp = false;
    }

    private IEnumerator UpdateBar(float perc)
    {
        p1hpBar.fillAmount = perc;

        while (p1decreaseBar.fillAmount - perc > 0.005f)
        {
            p1decreaseBar.fillAmount = Mathf.Lerp(p1decreaseBar.fillAmount, perc, 0.2f);
            yield return new WaitForSeconds(0.2f);
        }

        p1decreaseBar.fillAmount = perc;
    }

    private IEnumerator UpdateBar2(float perc)
    {
        p2hpBar.fillAmount = perc;

        while (p2decreaseBar.fillAmount - perc > 0.005f)
        {
            p2decreaseBar.fillAmount = Mathf.Lerp(p2decreaseBar.fillAmount, perc, 0.2f);
            yield return new WaitForSeconds(0.2f);
        }

        p2decreaseBar.fillAmount = perc;
    }
}