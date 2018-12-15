using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class UIController : MonoBehaviour
{
    public static UIController instance;
    [SerializeField] private float percent;
    [SerializeField] private Image hpBar;
    [SerializeField] private Image decreaseBar;

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    [ContextMenu("DEBUG BAR")]
    public void DebugBar()
    {
        UpdateHpBar(percent);
    }

    public void UpdateHpBar(float perc)
    {
        StartCoroutine(UpdateBar(perc));
    }

    private IEnumerator UpdateBar(float perc)
    {
        hpBar.fillAmount = perc;

        while (decreaseBar.fillAmount - perc > 0.005f)
        {
            decreaseBar.fillAmount = Mathf.Lerp(decreaseBar.fillAmount, perc, 0.1f);
            yield return new WaitForSeconds(0.2f);
        }

        decreaseBar.fillAmount = perc;
    }
}