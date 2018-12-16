using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TVController : MonoBehaviour
{
    public static TVController instance;
    [SerializeField] private List<TextMeshProUGUI> textMeshProUGUIs;
    [SerializeField] private List<TVTextItem> startingSeq;
    public List<ScoreBoard> scoreBoards;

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

    private void SetUpBoards()
    {
        foreach(ScoreBoard go in scoreBoards)
        {
            go.gameObject.SetActive(true);
        }
    }

    private void DeSetUpBoards()
    {
        foreach (ScoreBoard go in scoreBoards)
        {
            go.gameObject.SetActive(false);
        }
    }

    [ContextMenu("GELSODKSODKSOD")]
    public void StartSeq()
    {
        DeSetUpBoards();
        StartCoroutine(RunSequnce(startingSeq));
    }

    private IEnumerator RunSequnce(List<TVTextItem> sequence)
    {
        foreach (TVTextItem tvItem in sequence)
        {
            yield return new WaitForSeconds(tvItem.TextDelay);
            SetTVText(tvItem.Text);
        }

        SetUpBoards();
    }
}

[System.Serializable]
public class TVTextItem
{
    public string Text;
    public float TextDelay;
}