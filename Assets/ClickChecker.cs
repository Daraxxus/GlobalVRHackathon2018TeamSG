using UnityEngine;
using VRTK;
using UnityEngine.Events;

public class ClickChecker : MonoBehaviour
{
    [SerializeField] private UnityEvent events;
    private VRTK_ControllerEvents contEvt;
    // Use this for initialization
    void Start()
    {
        contEvt = GetComponent<VRTK_ControllerEvents>();
    }

    // Update is called once per frame
    void Update()
    {
        if (contEvt.triggerClicked)
        {
            events.Invoke();
        }
    }
}
