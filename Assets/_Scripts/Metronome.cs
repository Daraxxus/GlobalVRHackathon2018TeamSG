using System.Collections;
using UnityEngine;

public class Metronome : MonoBehaviour
{
    [SerializeField] private int beatPerMinute;
    public int BPM { get { return beatPerMinute; } }

    //Event call when beat is hit
    public delegate void OnBeatDown();
    /// <summary>
    /// Invoked when the beat is hit
    /// </summary>
    public event OnBeatDown OnBeatDownEvent;

    private void Awake()
    {
        StartMetronome();
    }

    public void StartMetronome()
    {
        StartCoroutine(Tick());
    }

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
