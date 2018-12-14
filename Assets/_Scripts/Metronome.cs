using System.Collections;
using UnityEngine;

public class Metronome : MonoBehaviour
{
    public static Metronome Instance { get; private set; }

    [SerializeField] private int beatPerMinute;
    public int BPM { get { return beatPerMinute; } }

    public bool Ticked { get; private set; }  = false;

    [SerializeField] private float timingWindow = 0.01f;

    [SerializeField] private GameObject testCube;

    //Event call when beat is hit
    public delegate void OnBeatDown();
    /// <summary>
    /// Invoked when the beat is hit
    /// </summary>
    public event OnBeatDown OnBeatDownEvent;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Debug.LogError("You have two instance of " + this.name + " in this scene.");

        //OnBeatDownEvent += TickedMe;
        //StartMetronome();
    }

    //private void Update()
    //{
    //    if (Ticked)
    //        Debug.Log("Bool ticked");
    //}

    //void TickedMe ()
    //{
    //    Debug.Log("Delegate ticked");
    //}

    /// <summary>
    /// Start metronome 
    /// </summary>
    public void StartMetronome()
    {
        StartCoroutine(Tick());
    }

    /// <summary>
    /// Stop Metronome 
    /// </summary>
    public void StopMetronome()
    {
        StopAllCoroutines();
    }

    IEnumerator Tick()
    {
        Ticked = false;
        testCube.SetActive(true);

        yield return new WaitForSeconds(60.0f / (float)beatPerMinute);

        Ticked = true;
        testCube.SetActive(false);

        //Do Something on the beat
        OnBeatDownEvent();
        yield return new WaitForSeconds(timingWindow);

        StartCoroutine(Tick());
    }
}
