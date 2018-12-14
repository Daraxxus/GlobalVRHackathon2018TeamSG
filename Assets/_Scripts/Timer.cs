using UnityEngine;

public class Timer
{
    private float delay;
    private float timeStamp;

    public Timer(float delay)
    {
        this.delay = delay;
    }

    public bool TimeIsUp()
    {
        if(Time.time > timeStamp)
        {
            timeStamp = Time.time + delay;
            return true;
        }
        return false;
    }
}
