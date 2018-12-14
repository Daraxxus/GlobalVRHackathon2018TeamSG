using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour {
    //------------------------------Singleton--------------------------------//
    public static GameManager Instance { get; private set; }

    public bool IsGameRunning { get; private set; } = false;

    //------------------------------Players--------------------------------//
    private PlayerBoxer player1;
    private PlayerBoxer player2;

    public PlayerBoxer Player1 { get { return player1; } set { player1 = value; } }
    public PlayerBoxer Player2 { get { return player2; } set { player2 = value; } }
    private enum Players { Player1, Player2 }
    private Players CurrentPlayer = Players.Player1;

    //------------------------------Turn States--------------------------------//
    //Attack = Attacking player perform actions
    //Defend = Defending player tries to copy actions
    //Action = Boxer in rink fight each other with pre-determined actions
    //Neutral = no actions, waiting for next round to start
    private enum TurnState { Attack, Defend, Action, Neutral }
    private TurnState CurrentTurnState = TurnState.Neutral;

    //------------------------------Recorded Moves--------------------------------//
    private List<BaseMove> AttackingPlayerMoves = new List<BaseMove> ();
    private List<BaseMove> DefendingPlayerMoves = new List<BaseMove> ();

    //------------------------------Timers--------------------------------//
    [SerializeField] private int noOfRounds;
    [SerializeField] private int timeTillMatchStart = 3;
    [SerializeField] private int timeForMatch = 5;
    [SerializeField] private int timeBetweenTurns = 1;
    [SerializeField] private int timeAfterMatch = 5;

    private bool isTimerRunning = false;

    // Use this for initialization
    void Awake () {
        if (Instance == null)
            Instance = this;
        else
            Debug.LogError ("You have two instance of " + this.name + " in this scene.");

        IsGameRunning = true;
    }

    // Update is called once per frame
    void Update () {
        if (IsGameRunning)
            GameLoop ();
    }

    public void StartGame () {
        IsGameRunning = true;
        CurrentTurnState = TurnState.Neutral;
    }

    void GameLoop () {
        //RunState ();
    }

    void RunState () {
        switch (CurrentTurnState) {
            //Neutral = no actions, waiting for next round to start
            case TurnState.Neutral:
                if (!isTimerRunning)
                    StartCoroutine (NeutralState ());
                break;

                //Attack = Attacking player perform actions
            case TurnState.Attack:
                //Start Metronome
                Metronome.Instance.StopMetronome ();
                Metronome.Instance.StartMetronome ();

                if (!isTimerRunning)
                    StartCoroutine (AttackState ());

                //Record move everytime timer ticks
                //if move was made when timer didnt tick, penalty no recording for the next 0.5s
                break;

                //Defend = Defending player tries to copy actions
            case TurnState.Defend:
                // Start Metronome
                Metronome.Instance.StopMetronome ();
                Metronome.Instance.StartMetronome ();

                if (!isTimerRunning)
                    StartCoroutine (DefendState ());

                //Record move everytime timer ticks
                //After time, play ding
                break;

                //Action = Boxer in rink fight each other with pre-determined actions
            case TurnState.Action:
                //Ding
                Debug.Log ("Ding ding action");

                //Loop through actions one by one and play animations for them
                //Annouce results

                //Check if game should end (after no. of rounds? after certain score is reached? Best of 3? 5?)

                //if (IsGameRunning) CurrentTurnState = TurnState.Neutral
                //else go to main menu 
                break;
        }
    }

    void SwitchCurrentPlayer () {
        CurrentPlayer++;
        if ((int) CurrentPlayer > 1) {
            CurrentPlayer = 0;
        }

        Debug.Log (CurrentPlayer);
    }

    void ReadCurrentPlayerMove () {

    }

    //------------------------------Timer Stuff--------------------------------//
    IEnumerator NeutralState () {
        isTimerRunning = true;

        //Wait for few seconds   
        for (int i = 0; i < timeTillMatchStart; i++) {
            Debug.Log (CurrentTurnState + " " + (timeTillMatchStart - i));
            yield return new WaitForSeconds (1);
        }

        //Play Ding Sound 
        Debug.Log ("Ding attack start");

        //CurrentTurnState++ <- goes into attack
        CurrentTurnState = TurnState.Attack;
        isTimerRunning = false;
    }

    IEnumerator AttackState () {
        isTimerRunning = true;
        yield return new WaitForSeconds (timeForMatch);

        //After time, play ding
        //Each turn lasts roughly 5-10s
        Debug.Log ("Ding attack end");

        //CurrentTurnState++ <- goes into defend
        CurrentTurnState = TurnState.Defend;
        isTimerRunning = false;
        Metronome.Instance.StopMetronome ();
        SwitchCurrentPlayer ();
    }

    IEnumerator DefendState () {
        isTimerRunning = true;

        yield return new WaitForSeconds (timeBetweenTurns);
        Debug.Log ("Ding defense start");

        yield return new WaitForSeconds (timeForMatch);

        //After time, play ding
        //Each turn lasts roughly 5-10s
        Debug.Log ("Ding defense end");

        yield return new WaitForSeconds (timeBetweenTurns);

        //CurrentTurnState++ <- goes into defend
        CurrentTurnState = TurnState.Action;
        isTimerRunning = false;
        Metronome.Instance.StopMetronome ();
    }
}