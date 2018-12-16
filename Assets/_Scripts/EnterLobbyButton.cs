using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using VRTK;
using TMPro;

public class EnterLobbyButton : VRTK_InteractableObject {
    [SerializeField] private GameObject lightCluster;
    [SerializeField] private GameObject ring;
    [SerializeField] private float scaleTime = 20.0f;
    [SerializeField] private TextMeshProUGUI textMeshPro;

    [SerializeField] private List<string> messagesThatCanShow = new List<string>();

    private Vector3 originalScale;
    private float scaledFactor;

    public bool isSelected { get; private set; } = false;
    private bool isScaling = false;

    protected override void Awake()
    {
        base.Awake();
        originalScale = ring.transform.localScale;
        scaledFactor = originalScale.x + 0.2f;
        textMeshPro.enabled = false;
    }
    public override void StartUsing(VRTK_InteractUse usingObject)
    {
        base.StartUsing(usingObject);
        Selected();
    }

    public override void StopUsing(VRTK_InteractUse usingObject)
    {
        base.StopUsing(usingObject);
        DeSelected();
    }

    public void ChangeScene()
    {
        //Loads the Lobby Scene
        if (isSelected)
        {
            SceneManager.LoadScene(1);
        }
    }

    public void Selected()
    {
        isSelected = true;
        lightCluster.SetActive(true);
        textMeshPro.text = messagesThatCanShow[Random.Range(0, messagesThatCanShow.Count)];
        textMeshPro.enabled = true;
        
        if (isScaling)
        {
            StopAllCoroutines();
            isScaling = false;
        }
        StartCoroutine(ScaleUp());
    }

    public void DeSelected()
    {
        isSelected = false;
        lightCluster.SetActive(false);
        textMeshPro.text = messagesThatCanShow[Random.Range(0, messagesThatCanShow.Count)];
        textMeshPro.enabled = false;
        if (isScaling)
        {
            StopAllCoroutines();
            isScaling = false;
        }
        StartCoroutine(ScaleDown());
    }

    IEnumerator ScaleUp()
    {
        isScaling = true;
        while (ring.transform.localScale.x != scaledFactor)
        {
            float x = Mathf.Lerp(ring.transform.localScale.x, scaledFactor, Time.deltaTime * scaleTime);
            ring.transform.localScale = new Vector3(x, x, x);
            yield return null;
        }
        isScaling = false;
    }

    IEnumerator ScaleDown()
    {
        isScaling = true;
        while (ring.transform.localScale.x != originalScale.x)
        {
            float x = Mathf.Lerp(ring.transform.localScale.x, originalScale.x, Time.deltaTime * scaleTime);
            ring.transform.localScale = new Vector3(x, x, x);
            yield return null;
        }
        isScaling = false;
    }
}
