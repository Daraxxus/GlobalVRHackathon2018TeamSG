using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TVController : MonoBehaviour
{
    public static TVController instance;
    [SerializeField] private List<TextMeshProUGUI> textMeshProUGUIs;
    [SerializeField] private List<TVTextItem> startingSeq;

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void SetTVText(string setText)
    {
        foreach (TextMeshProUGUI tmp in textMeshProUGUIs)
        {
            tmp.text = setText;
        }
    }

    [ContextMenu("GELSODKSODKSOD")]
    public void StartSeq()
    {
        StartCoroutine(RunSequnce(startingSeq));
    }

    private IEnumerator RunSequnce(List<TVTextItem> sequence)
    {
        foreach (TVTextItem tvItem in sequence)
        {
            yield return new WaitForSeconds(tvItem.TextDelay);
            SetTVText(tvItem.Text);
        }
    }
}

[System.Serializable]
public class TVTextItem
{
    public string Text;
    public float TextDelay;
}