using UnityEngine;
using VRTK;
using UnityEngine.Events;

public class ClickChecker : MonoBehaviour
{
    [SerializeField] private UnityEvent events;
    private VRTK_ControllerEvents contEvt;
    private VRTK_Pointer pointer;
    [SerializeField] private EnterLobbyButton lobby;
    // Use this for initialization
    void Start()
    {
        contEvt = GetComponent<VRTK_ControllerEvents>();
        pointer = GetComponent<VRTK_Pointer>();
        if (lobby == null)
        {
            lobby = FindObjectOfType<EnterLobbyButton>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!lobby.isSelected)
            contEvt.ForceTouchPad();

        if (contEvt.triggerClicked)
        {
            events.Invoke();
        }
    }
}
