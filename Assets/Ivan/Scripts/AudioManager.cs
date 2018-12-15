using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : Singleton<AudioManager> {

    [SerializeField] AudioSource bell;
	[SerializeField] AudioSource metronome;
	[SerializeField] List<AudioSource> audienceList;
	[SerializeField] AudioSource beep;
	[SerializeField] List<AudioSource> hitSoundList;
	[SerializeField] AudioSource movement;
	[SerializeField] AudioSource win;
	[SerializeField] AudioSource lose;
	
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		PlayAudience();
	}
    
    public void PlayBell()
    {
        if (!bell.isPlaying)
        {
            bell.Play();
        }
    }

	public void PlayMetronome()
	{
		if(!metronome.isPlaying)
			metronome.Play();
	}

	public void PlayAudience()
	{
		foreach(AudioSource audience in audienceList)
		{
			if(!audience.isPlaying)
				audience.Play();
			audience.loop = true;
		}
	}

	public void PlayBeep()
	{
		if(!beep.isPlaying)
			beep.Play();
	}

	public void PlayHit()
	{
		foreach(AudioSource hit in hitSoundList)
		{
			hit.Play();
		}
	}

	public void PlayMovement()
	{
		if(!movement.isPlaying)
			movement.Play();
	}

	public void PlayWin()
	{
		if(!win.isPlaying)
			win.Play();
	}

	public void PlayLose()
	{
		if(!lose.isPlaying)
			lose.Play();
	}
}
