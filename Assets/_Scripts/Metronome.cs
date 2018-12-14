using System.Collections;
using UnityEngine;

public class Metronome : MonoBehaviour
{
    public static Metronome Instance { get; private set; }

    [SerializeField] private int beatPerMinute;
    public int BPM { get { return beatPerMinute; } }

    //Event call when beat is hit
    public delegate void OnBeatDown();
    /// <summary>
    /// Invoked when the beat is hit
    /// </summary>
    public static event OnBeatDown OnBeatDownEvent;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Debug.LogError("You have two instance of " + this.name + " in this scene.");
        
        //StartMetronome();
    }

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
        yield return new WaitForSeconds(60.0f / (float)beatPerMinute);

        //Do Something on the beat
        OnBeatDownEvent();

        StartCoroutine(Tick());
    }
}
