using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Metronome : MonoBehaviour {
    [SerializeField] private int beatPerMinute; 
    public int BPM { get { return beatPerMinute; } }

    //time elapsed in seconds
    private float timeElapsed = 0.0f; 

    private void FixedUpdate()
    {
        timeElapsed += Time.deltaTime;
    }

    public bool GetBeat ()
    {
        float timeElapsedInMinutes = timeElapsed / 60.0f;
        float beatTime = 1 / beatPerMinute;

        return timeElapsedInMinutes == beatTime;
    }
}
