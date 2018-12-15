using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using TMPro;

public class UIController : MonoBehaviour
{
    public static UIController instance;
    [SerializeField] private float percent;
    [SerializeField] private Image p1hpBar;
    [SerializeField] private Image p1decreaseBar;
    [SerializeField] private Image p2hpBar;
    [SerializeField] private Image p2decreaseBar;
    [SerializeField] private Animator circleAnim;
    [SerializeField] private Image attackIcon;
    [SerializeField] private Image defendIcon;
    [SerializeField] private TextMeshProUGUI popupText;
    
    private PlayerBoxer localPlayer;

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
            return;
        }

        Metronome.Instance.OnBeatDownEvent += OnTick;
        GameManager.Instance.OnPlayerHealthChangeEvent += OnHpChanged;    
    }

    private void Update()
    {
        if (!localPlayer && GameManager.Instance?.Player1 && GameManager.Instance.Player2)
        {
            localPlayer = GameManager.Instance.Player1.photonView.IsMine ? GameManager.Instance.Player1 : GameManager.Instance.Player2;
            return;
        }

        if(localPlayer != null)
            UpdateMode(localPlayer.MyMoveTracker.isAttackMode);
    }

    private void OnDisable()
    {
        Metronome.Instance.OnBeatDownEvent -= OnTick;
        GameManager.Instance.OnPlayerHealthChangeEvent -= OnHpChanged;
    }

    public void UpdateMode(bool isAttack)
    {
        attackIcon.enabled = isAttack;
        defendIcon.enabled = !isAttack;
    }

    public void ClearMode()
    {
        attackIcon.enabled = false;
        defendIcon.enabled = false;
    }

    [ContextMenu("TICKKKK")]
    public void OnTick()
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
                UpdateHpBar1(perc);
                break;
            case GameManager.Players.Player2:
                UpdateBar2(perc);
                break;
            default:
                break;
        }
    }

    public void UpdateHpBar1(float perc)
    {
        StartCoroutine(UpdateBar(perc));
    }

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
        StartCoroutine(PopUpText(popText));
    }

    private IEnumerator PopUpText(string setText)
    {
        popupText.text = setText;
        float origin = popupText.fontSize;
        float increment = popupText.fontSize + 10;
        while (popupText.fontSize < increment - 0.05f)
        {
            popupText.fontSize = Mathf.Lerp(popupText.fontSize, increment, 0.1f);
            yield return new WaitForSeconds(0.017f);
        }

        popupText.fontSize = increment;

        while(popupText.fontSize > origin + 0.05f)
        {
            popupText.fontSize = Mathf.Lerp(popupText.fontSize, origin, 0.1f);
            yield return new WaitForSeconds(0.017f);
        }

        popupText.fontSize = origin;
        popupText.text = "";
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